using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.CloudCode;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class HamGame {
#if UNITY_EDITOR
    bool Practice=>testing;
    bool previewAllHamsters;
    int VisibleMask=>previewAllHamsters?(1<<(Bowl.MaxLevel+1))-1:profile.mask;
    void ToggleHamsterPreview(){
        if(renaming||choosingRename||privacyBusy)return;
        previewAllHamsters=!previewAllHamsters;
        if(!previewAllHamsters&&PreviewOnly)selected=profile.icon;
        if(room!=null){
            room=new RoomLife(VisibleMask,System.Environment.TickCount);
            room.SetActivities(Garden,Camp,Ocean,SpaceMap);pressedPet=null;
        }
    }
#else
    bool Practice=>false;
    int VisibleMask=>profile.mask;
#endif
    bool PreviewOnly=>(profile.mask&(1<<selected))==0;
    [System.Serializable] class Profile {
        public string nick;
        public int icon,mask=1;
    }
    Profile profile=new Profile();
    NicknameFilter names;
    void CheckExistingName(){
        if(Valid(profile.nick))return;
        profile.nick="Ham"+Random.Range(1000,10000);
        PlayerPrefs.SetInt("ham.nameSet",0);
        PlayerPrefs.SetInt("ham.dirty",1);
    }
    string draft,notice,resultRank,session;
    int selected,offset,request;
    bool ranks,editing,weekly;
    List<LeaderboardEntry> entries=new List<LeaderboardEntry>();
    LeaderboardEntry mine;
    Task queue=Task.CompletedTask;
    string RandomNick(){
        int a=Random.Range(0,5),b=Random.Range(0,5),n=Random.Range(10,100);
        if(EN)return new[]{"Tiny","Cozy","Puff","Moch","Mini"}[a]+new[]{"Ham","Bean","Bun","Paw","Pop"}[b]+n;
        if(JP)return new[]{"もち","ふわ","ころ","ぷに","まる"}[a]+new[]{"ハム","まめ","もち","プリン","りす"}[b]+n;
        return new[]{"말랑","포근","동글","통통","반짝"}[a]+new[]{"찹쌀","인절미",THam,"콩떡","모찌"}[b]+n;
    }
    void InitProfile(){
        names=new NicknameFilter(Resources.Load<TextAsset>("NicknameRules").text);
        if(!PlayerPrefs.HasKey("ham.nameSet")){
            PlayerPrefs.SetInt("ham.nameSet",PlayerPrefs.HasKey("ham.nick")?1:0);
        }
        profile.nick=PlayerPrefs.GetString("ham.nick",RandomNick());
        profile.mask=PlayerPrefs.GetInt("ham.mask",1)|1;
        profile.icon=PlayerPrefs.GetInt("ham.icon",0);
        CheckExistingName();
        SaveLocal();
        if(Linked)queue=Sync(queue);
    }
    bool Linked=>!string.IsNullOrEmpty(Application.cloudProjectId);
    void SaveLocal(){
        PlayerPrefs.SetString("ham.nick",profile.nick);
        PlayerPrefs.SetInt("ham.mask",profile.mask);
        PlayerPrefs.SetInt("ham.icon",profile.icon);
        PlayerPrefs.Save();
    }
    void Unlock(int level){
        if(level<=10&&(profile.mask&(1<<level))==0){profile.mask|=1<<level;SaveLocal();}
    }
    async Task Login(){
        if(UnityServices.State!=ServicesInitializationState.Initialized)await UnityServices.InitializeAsync();
        if(!AuthenticationService.Instance.IsSignedIn)await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }
    async Task<Profile> Call(string op,string id="",int score=0,int drops=0){
        await Login();
        return await CloudCodeService.Instance.CallEndpointAsync<Profile>("HamRank",
            new Dictionary<string,object>{{"op",op},{"id",id},{"score",score},{"drops",drops},
            {"nick",profile.nick},{"icon",profile.icon},{"mask",profile.mask}});
    }
    async Task Sync(Task before){
        await before;
        try{
            var p=await Call(PlayerPrefs.GetInt("ham.dirty")==1?"save":"load");
            if(!this||p==null||string.IsNullOrEmpty(p.nick))return;
            profile.mask|=p.mask;
            if(PlayerPrefs.GetInt("ham.dirty")==0){profile.nick=p.nick;profile.icon=p.icon;}
            CheckExistingName();
            SaveLocal();
        }catch(System.Exception e){Debug.LogWarning("프로필 연결 실패 "+e.GetType().Name);}
    }
    void BeginRank(){
        session=System.Guid.NewGuid().ToString("N");
        resultRank=TLocal;
        if(Linked)queue=Send(queue,"start",session);
    }
    void FinishRank(){
        PlayerPrefs.Save();
        if(!Linked||game.score==0)return;
        resultRank=TChecking;
        queue=Send(queue,"finish",session,game.score,count);
    }
    async Task Send(Task before,string op,string id,int score=0,int drops=0){
        await before;
        try{
            await Call(op,id,score,drops);
            if(!this)return;
            if(op=="save"){PlayerPrefs.SetInt("ham.dirty",0);PlayerPrefs.Save();}
            if(op!="finish")return;
            var nearby=(await LeaderboardsService.Instance.GetPlayerRangeAsync("ham_all",
                new GetPlayerRangeOptions{RangeLimit=1})).Results;
            var own=nearby.Find(a=>a.PlayerId==AuthenticationService.Instance.PlayerId);
            if(own==null||id!=session)return;
            var prev=nearby.Find(a=>a.Rank==own.Rank-1);
            resultRank=TAll+" "+RankText(own.Rank+1);
            if(prev!=null){
                var gap=prev.Score-own.Score+1;
                resultRank+=L("   앞 순위 추월까지 "+gap+"점","   "+gap+" pts to move up","   あと"+gap+"点でランクアップ");
            }
        }catch(System.Exception e){
            if(op=="finish"&&session==id)resultRank=TRankError;
            Debug.LogWarning("랭킹 "+op+" "+e.GetType().Name);
        }
    }
    async void ShowRanks(){
        int token=++request;
        ranks=true;offset=0;entries.Clear();mine=null;
        notice=TLoading;
        if(!Linked){notice=TOffline;return;}
        string board=weekly?"ham_week":"ham_all";
        try{
            await queue;
            await Login();
            var list=(await LeaderboardsService.Instance.GetScoresAsync(board,
                new GetScoresOptions{Limit=100,IncludeMetadata=true})).Results;
            if(!this||token!=request)return;
            entries=list;notice=list.Count==0?TFirst:"";
            string uid=AuthenticationService.Instance.PlayerId;
            mine=list.Find(a=>a.PlayerId==uid);
            if(mine==null&&list.Count>=100){
                var own=(await LeaderboardsService.Instance.GetScoresByPlayerIdsAsync(board,new List<string>{uid})).Results;
                if(token==request)mine=own.Find(a=>a.PlayerId==uid);
            }
        }catch(System.Exception e){
            if(token==request)notice=TRetry;
            Debug.LogWarning("랭킹 조회 "+e.GetType().Name);
        }
    }
    Rect Slot(int i)=>new Rect(42+i%4*94,276+i/4*96,84,86);
    void DrawFriendTeaser(Rect r){
        Box(r.x,r.y,r.width,r.height,CardColor,18);
        float x=r.center.x,y=r.y;
        for(int side=-1;side<=1;side+=2)
            Box(x+side*14-7,y+7,14,14,AccentColor,7);
        Box(x-21,y+12,42,33,AccentColor,16);
        Label(x-18,y+11,36,32,"?",19,PanelColor);
        Glint(x-29,y+27,5);
        Glint(x+28,y+15,6);
        Label(r.x+3,y+46,78,18,L("새 친구가","New friend","新しい友だち"),13,InkColor);
        Label(r.x+3,y+64,78,18,L("오고 있어요!","on the way!","もうすぐ！"),13,InkColor);
    }
    void RankInput(){
        if(room!=null){RoomInput();return;}
        if(RenameInput())return;
        if(Input.GetKeyDown(KeyCode.Escape)){if(editing)editing=false;else ranks=false;return;}
        if(!Input.GetMouseButtonUp(0))return;
        bool Hit(int a,int b,int w,int h)=>new Rect(a,b,w,h).Contains(pointer);
        if(editing){
            if(Hit(28,713,185,58)){editing=false;return;}
            if(Hit(266,29,145,52)){OpenRoom();return;}
            if(Hit(296,152,110,54))draft=RandomNick();
            for(int i=0;i<11;i++)if(Slot(i).Contains(pointer)&&(VisibleMask&(1<<i))!=0)selected=i;
            if(Hit(237,713,185,58)&&!PreviewOnly&&Valid(draft)){
                if(NeedsRename)OpenRenameChoice();else SaveProfile(draft,selected);
            }
            return;
        }
        if(Hit(237,713,185,58)){ranks=false;return;}
        if(Hit(28,713,185,58)){renameMessage="";draft=profile.nick;selected=profile.icon;editing=true;return;}
        if(Hit(28,88,394,54)){weekly=pointer.x>225;ShowRanks();}
        if(Hit(32,553,90,48)&&offset>0)offset-=10;
        if(Hit(328,553,90,48)&&offset+10<entries.Count)offset+=10;
    }
    bool Valid(string s)=>names.Check(s)==NicknameFilter.Result.Allowed;
    void NameField(){
        // Start with an empty style in the garden so high-DPI skins cannot overlay a dark field.
        var style=Garden||Ocean||SpaceMap?new GUIStyle():new GUIStyle(GUI.skin.textField);
        style.font=nameFont;style.fontSize=21;style.alignment=TextAnchor.MiddleCenter;
        if(Garden||Ocean||SpaceMap)style.padding=new RectOffset(8,8,0,0);
        if(CurrentMap!=Theme.Home){
            if(Event.current.type==EventType.Repaint){
                Box(44,152,242,54,OutlineColor,17);
                Box(46,154,238,50,Garden?0xfffdf4u:CardColor,15);
            }
            style.normal.background=style.hover.background=style.active.background=style.focused.background=null;
            style.normal.textColor=style.hover.textColor=style.active.textColor=style.focused.textColor=C(InkColor);
        }
        draft=GUI.TextField(new Rect(44,152,242,54),draft,10,style);
    }
    void Chip(float x,float y,float w,float h,string text,bool active=false){
        Box(x,y,w,h,active?ActionColor:SoftColor,18);
        Label(x,y,w,h,text,18,active?ActionInk:InkColor);
    }
    void DrawRanks(){
        if(room!=null){DrawRoom();return;}
        if(CurrentMap!=Theme.Home)Box(11,13,428,774,OutlineColor,35);
        Box(14,16,422,768,PanelColor,32);
#if UNITY_EDITOR
        if(seedDialog){DrawSeedDialog();return;}
#endif
        if(choosingRename){DrawRenameChoice();return;}
        if(renaming){DrawRename();return;}
        if(editing){
            Label(30,29,210,52,TMyHam,28,InkColor);
            uint roomButton=CurrentMap switch {
                Theme.Garden=>0xff96beu,
                Theme.Camp=>0x9faefau,
                Theme.Ocean=>0x63d2ceu,
                Theme.Space=>0xb19afau,
                _=>0xffbf80u
            };
            Box(266,29,145,52,roomButton,18);
            Label(266,29,145,52,RoomTitle,18,Camp?0x302e55u:InkColor);
        }else Label(0,29,450,49,TBoard,30,InkColor);
        Chip(28,713,185,58,editing?TCancel:TProfile);
        if(!editing)Chip(237,713,185,58,TBack,true);
        if(editing){
#if UNITY_EDITOR
            Label(43,96,175,38,TName,20,InkColor);
            DrawProfileSeeds(221,92);
#else
            Label(0,96,450,38,TName,20,InkColor);
#endif
            NameField();Chip(296,152,110,54,TRandom);
            var result=names.Check(draft);
            bool valid=result==NicknameFilter.Result.Allowed;
            if(PreviewOnly)Chip(237,713,185,58,L("미리보기 전용","Preview only","プレビュー専用"));
            else if(valid)Chip(237,713,185,58,NeedsRename?L("변경 방법 선택","Rename options","変更方法"):TSave,true);
            else{
                Box(237,713,185,58,Camp?0x393c57u:Garden?0xeedee5u:0xeadfd0u,18);
                Label(237,713,185,58,L("저장 불가","Can't save","保存できません"),18,Camp?0xc5c7dcu:0x705e57u);
            }
            string hint=result==NicknameFilter.Result.Blocked
                ?L("사용할 수 없는 닉네임이에요. 다른 이름을 골라 주세요.","Please choose a different nickname.","この名前は使えません。別の名前を選んでね。")
                :valid&&draft!=profile.nick?L("사용할 수 있는 닉네임이에요","Nickname allowed.","使える名前です。"):THint;
            Label(22,214,406,42,hint,16,valid?InkColor:Camp?0xffabbcu:AccentColor);
            for(int i=0;i<11;i++){
                Rect r=Slot(i);bool open=(VisibleMask&(1<<i))!=0;
                if(i==selected&&CurrentMap!=Theme.Home)Box(r.x-2,r.y-2,r.width+4,r.height+4,AccentColor,20);
                Box(r.x,r.y,r.width,r.height,i==selected?SelectedColor:CardColor,18);
                if(open)Pic(i,r.center.x,r.center.y-8,26);
                Label(r.x,r.y+55,84,28,LevelText(i+1),14,InkColor);
                if(!open)Label(r.x,r.y,84,56,TLocked,16,InkColor);
            }
            DrawFriendTeaser(Slot(11));
            float gridBottom=Slot(Bowl.MaxLevel).yMax;
            float bottom=PrivacyRequired?657:707;
            bool showNotice=!PreviewOnly&&valid&&(NeedsRename||renameMessage!="");
            if(showNotice){
                bottom-=30;
                Label(32,bottom,386,30,RenameHint,15,InkColor);
            }
            var info=HamInfo(selected);
            float mid=(gridBottom+bottom)*.5f;
            Box(42,mid-33,366,66,CardColor,18);
            Label(52,mid-32,346,32,info.name,21,AccentColor);
            Label(52,mid,346,29,info.bio,15,InkColor);
            DrawPrivacy();
            return;
        }
        Chip(28,88,185,54,TAll,!weekly);Chip(237,88,185,54,TWeek,weekly);
        Label(0,143,450,31,weekly?TReset:TTop,14,InkColor);
        for(int i=0;i<10&&offset+i<entries.Count;i++){
            var a=entries[offset+i];int y=175+i*37;
            Profile p=null;
            if(a==mine)p=profile;
            else if(!string.IsNullOrEmpty(a.Metadata))try{p=JsonUtility.FromJson<Profile>(a.Metadata);}catch(System.ArgumentException){}
            if(a==mine||i%2==0)Box(28,y,394,36,a==mine?SelectedColor:CardColor,12);
            Label(30,y,57,36,RankText(a.Rank+1),15,InkColor);
            Pic(Mathf.Clamp(p?.icon??0,0,10),107,y+18,15);
            Label(128,y,191,36,Valid(p?.nick)?p.nick:THam,15,InkColor);
            Label(319,y,98,36,a.Score.ToString("N0"),15,a==mine?InkColor:AccentColor);
        }
        Label(0,348,450,46,notice,18,InkColor);
        Chip(32,553,90,48,TPrev);Chip(328,553,90,48,TNext);
        Label(125,553,200,48,(offset/10+1)+" / "+Mathf.Max(1,(entries.Count+9)/10),17,InkColor);
        Box(28,615,394,82,CardColor,20);
        Pic(profile.icon,75,656,29);
        Label(114,619,287,35,profile.nick,18,InkColor);
        Label(114,654,287,35,mine==null?L("기기 최고 ","Device best ","端末ベスト ")+ScoreText(best.ToString()):RankText(mine.Rank+1)+"   "+ScoreText(mine.Score.ToString()),17,AccentColor);
    }
}
