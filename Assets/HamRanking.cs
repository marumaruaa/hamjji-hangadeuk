using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.CloudCode;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

public partial class HamGame {
#if UNITY_EDITOR
    bool Practice=>testing;
#else
    bool Practice=>false;
#endif
    [System.Serializable] class Profile {
        public string nick;
        public int icon,mask=1;
    }
    Profile profile=new Profile();
    string draft,notice,resultRank,session;
    int selected,offset,request;
    bool ranks,editing,weekly;
    List<LeaderboardEntry> entries=new List<LeaderboardEntry>();
    LeaderboardEntry mine;
    Task queue=Task.CompletedTask;
    string RandomNick()=>new[]{"말랑","포근","동글","통통","반짝"}[Random.Range(0,5)]+
        new[]{"찹쌀","인절미","햄찌","콩떡","모찌"}[Random.Range(0,5)]+Random.Range(10,100);
    void InitProfile(){
        profile.nick=PlayerPrefs.GetString("ham.nick",RandomNick());
        profile.mask=PlayerPrefs.GetInt("ham.mask",1)|1;
        profile.icon=PlayerPrefs.GetInt("ham.icon",0);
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
            SaveLocal();
        }catch(System.Exception e){Debug.LogWarning("프로필 연결 실패 "+e.GetType().Name);}
    }
    void BeginRank(){
        session=System.Guid.NewGuid().ToString("N");
        resultRank="기기 기록만 저장";
        if(Linked)queue=Send(queue,"start",session);
    }
    void FinishRank(){
        PlayerPrefs.Save();
        if(!Linked||game.score==0)return;
        resultRank="순위 확인 중";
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
            resultRank="전체 "+(own.Rank+1)+"위"+(prev==null?"":"   앞 순위 추월까지 "+(prev.Score-own.Score+1)+"점");
        }catch(System.Exception e){
            if(op=="finish"&&session==id)resultRank="온라인 순위 확인 실패";
            Debug.LogWarning("랭킹 "+op+" "+e.GetType().Name);
        }
    }
    async void ShowRanks(){
        int token=++request;
        ranks=true;offset=0;entries.Clear();mine=null;
        notice="랭킹을 불러오는 중";
        if(!Linked){notice="클라우드 연결 전이에요";return;}
        string board=weekly?"ham_week":"ham_all";
        try{
            await queue;
            await Login();
            var list=(await LeaderboardsService.Instance.GetScoresAsync(board,
                new GetScoresOptions{Limit=100,IncludeMetadata=true})).Results;
            if(!this||token!=request)return;
            entries=list;notice=list.Count==0?"첫 기록을 남겨 보세요":"";
            string uid=AuthenticationService.Instance.PlayerId;
            mine=list.Find(a=>a.PlayerId==uid);
            if(mine==null&&list.Count>=100){
                var own=(await LeaderboardsService.Instance.GetScoresByPlayerIdsAsync(board,new List<string>{uid})).Results;
                if(token==request)mine=own.Find(a=>a.PlayerId==uid);
            }
        }catch(System.Exception e){
            if(token==request)notice="연결 실패 · 탭을 눌러 재시도";
            Debug.LogWarning("랭킹 조회 "+e.GetType().Name);
        }
    }
    Rect Slot(int i)=>new Rect(42+i%4*94,276+i/4*96,84,86);
    void RankInput(){
        if(Input.GetKeyDown(KeyCode.Escape)){if(editing)editing=false;else ranks=false;return;}
        if(!Input.GetMouseButtonUp(0))return;
        bool Hit(int a,int b,int w,int h)=>new Rect(a,b,w,h).Contains(pointer);
        if(Hit(28,713,185,58)){if(editing)editing=false;else ranks=false;return;}
        if(editing){
            if(Hit(296,152,110,54))draft=RandomNick();
            for(int i=0;i<11;i++)if(Slot(i).Contains(pointer)&&(profile.mask&(1<<i))!=0)selected=i;
            if(Hit(237,713,185,58)&&Valid(draft)){
                profile.nick=draft;profile.icon=selected;editing=false;
                PlayerPrefs.SetInt("ham.dirty",1);SaveLocal();
                if(Linked)queue=Send(queue,"save","");
                ShowRanks();
            }
            return;
        }
        if(Hit(237,713,185,58)){draft=profile.nick;selected=profile.icon;editing=true;}
        if(Hit(28,88,394,54)){weekly=pointer.x>225;ShowRanks();}
        if(Hit(32,553,90,48)&&offset>0)offset-=10;
        if(Hit(328,553,90,48)&&offset+10<entries.Count)offset+=10;
    }
    bool Valid(string s)=>s!=null&&Regex.IsMatch(s,@"\A[가-힣A-Za-z0-9]{2,10}\z");
    void NameField(){
        var style=new GUIStyle(GUI.skin.textField){font=font,fontSize=23,alignment=TextAnchor.MiddleCenter};
        draft=GUI.TextField(new Rect(44,152,242,54),draft,10,style);
    }
    void Chip(float x,float y,float w,float h,string text,bool active=false){
        Box(x,y,w,h,active?berry:0xffdfaa,18);
        Label(x,y,w,h,text,18,active?white:brown);
    }
    void DrawRanks(){
        Box(14,16,422,768,white,32);
        Label(0,29,450,49,editing?"내 햄찌":"햄찌 랭킹",30);
        Chip(28,713,185,58,editing?"취소":"돌아가기");
        Chip(237,713,185,58,editing?"저장":"내 프로필",!editing||Valid(draft));
        if(editing){
            Label(0,96,450,38,"공개 닉네임",20);
            NameField();Chip(296,152,110,54,"랜덤");
            Label(0,214,450,42,"한글 · 영문 · 숫자 2~10자",16,Valid(draft)?brown:berry);
            for(int i=0;i<11;i++){
                Rect r=Slot(i);bool open=(profile.mask&(1<<i))!=0;
                Box(r.x,r.y,r.width,r.height,i==selected?0xffc174u:0xffeed7u,18);
                if(open)Pic(i,r.center.x,r.center.y-8,26);
                Label(r.x,r.y+55,84,28,(i+1)+"단계",14);
                if(!open)Label(r.x,r.y,84,56,"잠김",16);
            }
            Label(0,581,450,35,"직접 합쳐 만든 햄찌를 골라 봐요",17);
            Label(0,628,450,35,"다른 사람에게는 최고점 달성 당시 모습이 보여요",14);
            return;
        }
        Chip(28,88,185,54,"전체",!weekly);Chip(237,88,185,54,"이번 주",weekly);
        Label(0,143,450,31,weekly?"월요일 0시 갱신 · 한국 시간":"역대 최고 점수 100명",14);
        for(int i=0;i<10&&offset+i<entries.Count;i++){
            var a=entries[offset+i];int y=175+i*37;
            Profile p=null;
            if(a==mine)p=profile;
            else if(!string.IsNullOrEmpty(a.Metadata))try{p=JsonUtility.FromJson<Profile>(a.Metadata);}catch(System.ArgumentException){}
            if(a==mine||i%2==0)Box(28,y,394,36,a==mine?0xffd48du:0xffefdbu,12);
            Label(30,y,57,36,(a.Rank+1)+"위",15);
            Pic(Mathf.Clamp(p?.icon??0,0,10),107,y+18,15);
            Label(128,y,191,36,Valid(p?.nick)?p.nick:"햄찌",15);
            Label(319,y,98,36,a.Score.ToString("N0"),15,berry);
        }
        Label(0,348,450,46,notice,18);
        Chip(32,553,90,48,"이전");Chip(328,553,90,48,"다음");
        Label(125,553,200,48,(offset/10+1)+" / "+Mathf.Max(1,(entries.Count+9)/10),17);
        Box(28,615,394,82,0xffebc3,20);
        Pic(profile.icon,75,656,29);
        Label(114,619,287,35,profile.nick,18);
        Label(114,654,287,35,mine==null?"기기 최고 "+best+"점":(mine.Rank+1)+"위   "+mine.Score+"점",17,berry);
    }
}
