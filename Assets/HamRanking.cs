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
        if(introId>=0&&!HasIntro(introId))introId=-1;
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
    const string WelcomeDone="ham.welcomeDone";
    bool welcomeNaming;
    string welcomeNick;
    Rect RollName=>new Rect(329,381,60,60);
    Rect JoinGame=>new Rect(76,542,298,64);
    void BeginWelcomeName(){
        welcomeNaming=true;pressed=-1;
        PlayerPrefs.SetInt(WelcomeDone,0);
        RollWelcomeName();
    }
    void RollWelcomeName(){
        for(int i=0;i<16;i++){
            string candidate=RandomNick();
            if(candidate!=welcomeNick&&Valid(candidate)){welcomeNick=candidate;return;}
        }
        welcomeNick=welcomeNick=="Ham1234"?"Ham5678":"Ham1234";
    }
    void WelcomeNameInput(){
        int hit=RollName.Contains(pointer)?0:JoinGame.Contains(pointer)?1:-1;
        if(Input.GetMouseButtonDown(0))pressed=hit;
        if(!Input.GetMouseButtonUp(0))return;
        int choice=pressed;pressed=-1;
        if(choice<0||choice!=hit)return;
        if(choice==0){RollWelcomeName();Sound("Tap",.34f);return;}
        if(!Valid(welcomeNick))return;
        PlayerPrefs.SetInt(WelcomeDone,1);
        PlayerPrefs.SetInt("ham.nameSet",1);
        welcomeNaming=false;
        SaveProfile(welcomeNick,profile.icon);
        Sound("Tap",.34f);
    }
    void DrawWelcomeName(){
        bool paint=Event.current.type==EventType.Repaint;
        if(paint){
            var b=FullScreenRect;
            Box(b.x,b.y,b.width,b.height,0xffe1b6);
            for(float x=b.x;x<b.xMax;x+=48)Box(x,b.y,24,b.height,white,0,.22f);
            for(float y=b.y;y<b.yMax;y+=48)Box(b.x,y,b.width,24,white,0,.22f);
            Box(25,204,400,468,0xb27445,36,.24f);
            Box(25,196,400,468,0xfff9ed,36);
            Pic(0,225,185,73,0,Bowl.Ball.Face.Happy);
            Glint(122,178,12);Glint(334,150,15);Glint(315,185,7);
            Label(42,266,366,48,L("햄찌들이 기다리고 있었어요!","We've been waiting for you!","みんなで待ってたよ！"),23,apricotInk);
            Label(42,315,366,42,L("집사님의 이름을 알려주세요!","What should we call you?","飼い主さんの名前を教えてね！"),18,brown);
            Box(61,381,256,60,0xe3ac79,18);Box(63,383,252,56,white,16);
            var die=RollName;
            if(pressed==0)die.y+=3;
            Box(die.x,die.y,60,60,apricot,18);
            Box(die.x+12,die.y+12,36,36,white,10);
            for(int i=-1;i<=1;i++){
                Box(die.x+27+i*9,die.y+27+i*9,6,6,apricotInk,3);
                if(i!=0)Box(die.x+27+i*9,die.y+27-i*9,6,6,apricotInk,3);
            }
        }
        var style=new GUIStyle{font=nameFont,fontSize=21,alignment=TextAnchor.MiddleCenter};
        style.normal.textColor=style.hover.textColor=style.focused.textColor=style.active.textColor=C(apricotInk);
        welcomeNick=GUI.TextField(new Rect(67,384,244,54),welcomeNick,10,style);
        if(!paint)return;
        var result=names.Check(welcomeNick);
        bool valid=result==NicknameFilter.Result.Allowed;
        Label(46,450,358,36,result==NicknameFilter.Result.Blocked?
            L("다른 이름을 골라 주세요","Please choose another name.","別の名前を選んでね。"):THint,15,valid?brown:berry);
        Label(46,485,358,32,L("랭킹에 공개되는 닉네임이에요","This name appears on the leaderboard.","ランキングに表示される名前です。"),14,0x86624c);
        var join=JoinGame;
        if(pressed==1&&valid)join.y+=3;
        Box(join.x,join.y+4,join.width,join.height,valid?apricotShadow:0xd4c6b9u,26);
        Box(join.x,join.y,join.width,join.height,valid?apricot:0xeee4dau,26);
        Label(join.x,join.y,join.width,join.height,L("함께하기","Let's go!","はじめる"),23,valid?apricotInk:0x8e7b70u);
    }
    void InitProfile(){
        names=new NicknameFilter(Resources.Load<TextAsset>("NicknameRules").text);
        // A saved nickname predating onboarding counts as an existing profile.
        welcomeNaming=PlayerPrefs.GetInt(WelcomeDone,PlayerPrefs.HasKey("ham.nick")?1:0)==0;
        if(!PlayerPrefs.HasKey("ham.nameSet")){
            PlayerPrefs.SetInt("ham.nameSet",PlayerPrefs.HasKey("ham.nick")?1:0);
        }
        profile.nick=PlayerPrefs.GetString("ham.nick",RandomNick());
        profile.mask=PlayerPrefs.GetInt("ham.mask",1)|1;
        profile.icon=PlayerPrefs.GetInt("ham.icon",0);
        CheckExistingName();
        if(welcomeNaming)BeginWelcomeName();
        SaveLocal();
        if(!welcomeNaming&&Linked)queue=Sync(queue);
    }
    bool Linked=>!string.IsNullOrEmpty(Application.cloudProjectId);
    void SaveLocal(){
        PlayerPrefs.SetString("ham.nick",profile.nick);
        PlayerPrefs.SetInt("ham.mask",profile.mask);
        PlayerPrefs.SetInt("ham.icon",profile.icon);
        PlayerPrefs.Save();
    }
    void Unlock(int level){
        if(level<=10&&(profile.mask&(1<<level))==0){profile.mask|=1<<level;GiveCookies(30);SaveLocal();}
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
            bool useCloudPets=true;
#if UNITY_EDITOR
            // Read after the await so a reset during login also takes effect.
            useCloudPets=!localPetReset;
#endif
            if(useCloudPets)profile.mask|=p.mask;
            if(PlayerPrefs.GetInt("ham.dirty")==0){
                profile.nick=p.nick;
                if(useCloudPets)profile.icon=p.icon;
            }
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
    bool loadingRanks;
    async void ShowRanks(bool refresh=false){
        if(refresh&&loadingRanks)return;
        int previousOffset=refresh?offset:0;
        int token=++request;
        ranks=true;offset=0;entries.Clear();mine=null;
        notice=TLoading;
        loadingRanks=Linked;
        if(!loadingRanks){notice=TOffline;return;}
        string board=weekly?"ham_week":"ham_all";
        try{
            await queue;
            await Login();
            var list=(await LeaderboardsService.Instance.GetScoresAsync(board,
                new GetScoresOptions{Limit=100,IncludeMetadata=true})).Results;
            if(!this||token!=request)return;
            entries=list;notice=list.Count==0?TFirst:"";
            offset=Mathf.Min(previousOffset,Mathf.Max(0,list.Count-1)/10*10);
            string uid=AuthenticationService.Instance.PlayerId;
            mine=list.Find(a=>a.PlayerId==uid);
            if(mine==null&&list.Count>=100){
                var own=(await LeaderboardsService.Instance.GetScoresByPlayerIdsAsync(board,new List<string>{uid})).Results;
                if(token==request)mine=own.Find(a=>a.PlayerId==uid);
            }
        }catch(System.Exception e){
            if(token==request&&entries.Count==0)notice=TRetry;
            Debug.LogWarning("랭킹 조회 "+e.GetType().Name);
        }finally{
            if(token==request)loadingRanks=false;
        }
    }
    Rect Slot(int i)=>new Rect(42+i%4*94,276+i/4*96,84,86);
    void DrawFriendTeaser(Rect r){
        Box(r.x,r.y,r.width,r.height,CardColor,18);
        float x=r.center.x,y=r.y;
        if(HasAlien){
            AlienArt(x,y+33,24,true);
            Label(r.x+3,y+57,r.width-6,26,alienName,14,InkColor);
            return;
        }
        for(int side=-1;side<=1;side+=2)
            Box(x+side*14-7,y+7,14,14,AccentColor,7);
        Box(x-21,y+12,42,33,AccentColor,16);
        Label(x-18,y+11,36,32,"?",19,PanelColor);
        Glint(x-29,y+27,5);
        Glint(x+28,y+15,6);
        Label(r.x+3,y+46,78,18,L("새 친구가","New friend","新しい友だち"),13,InkColor);
        Label(r.x+3,y+64,78,18,L("오고 있어요!","on the way!","もうすぐ！"),13,InkColor);
    }
    int introId=-1;
    float introStart,heartStart;
    Bowl.Ball introPet;
    const int IntroCount=Bowl.MaxLevel+1;
    bool HasIntro(int id)=>id>=0&&id<IntroCount&&(VisibleMask&(1<<id))!=0;
    Rect IntroClose=>new Rect(337,70,48,48);
    Rect IntroPick=>new Rect(70,666,310,58);
    Rect IntroArrow(int dir)=>new Rect(199+dir*135,182,52,52);
    void OpenIntro(int id){
        introId=id;
        introStart=Time.unscaledTime;
        heartStart=-10;
        introPet=new Bowl.Ball(id,0,0);
        Sound("Tap",.34f);
    }
    int NextIntro(int dir){
        for(int n=1;n<IntroCount;n++){
            int id=(introId+dir*n+IntroCount)%IntroCount;
            if(HasIntro(id))return id;
        }
        return introId;
    }
    void IntroInput(){
        if(Input.GetKeyDown(KeyCode.Escape)||!HasIntro(introId)){introId=-1;return;}
        if(!Input.GetMouseButtonUp(0))return;
        if(introId==7&&StudioKey(false).Contains(pointer)){OpenStudio();return;}
        if(introId==7&&StudioKey(true).Contains(pointer)){OpenAlbum();return;}
        if(PetEdit.Contains(pointer)&&CanNamePet){petDraft=HamInfo(introId).name;petNaming=true;return;}
        if(IntroClose.Contains(pointer)||IntroPick.Contains(pointer)){
            if(IntroPick.Contains(pointer))selected=introId;
            introId=-1;Sound("Tap",.34f);return;
        }
        if(new Rect(136,119,178,178).Contains(pointer)){
            heartStart=Time.unscaledTime;Sound("Tap",.34f);return;
        }
        for(int dir=-1;dir<=1;dir+=2)
            if(IntroArrow(dir).Contains(pointer)&&NextIntro(dir)!=introId)OpenIntro(NextIntro(dir));
    }
    (string tags,string summary,string likes,string dislikes,string quirk) IntroDetails(int id)=>id switch {
        0=>(L("#순수한  #막내","#Innocent  #Youngest","#素直  #末っ子"),
            L("세상 모든 게 신기한 마을의 막내예요.","Everything is new to this little one.","何もかもが新鮮な村の末っ子。"),
            L("햇빛과 해바라기씨","Sunshine and sunflower seeds","日なたとひまわりの種"),
            L("혼자 남겨지는 것","Being left alone","ひとりぼっち"),
            L("신나면 새싹이 살랑살랑 흔들려요.","The sprout sways with joy.","うれしいと芽がゆらゆら。")),
        1=>(L("#호기심쟁이  #소식통","#Curious  #Scout","#好奇心旺盛  #情報通"),
            L("작은 소리도 놓치지 않는 소식통이에요.","Those ears catch every little sound.","小さな音も聞き逃さない情報通。"),
            L("낯선 곳과 바스락거리는 소리","New places and rustling sounds","初めての場所とカサカサいう音"),
            L("너무 조용한 방","A room that’s too quiet","静かすぎる部屋"),
            L("씨앗 소리에 두 귀가 쫑긋해요.","Ears perk up at the sound of seeds.","種の音がすると耳がぴん！")),
        2=>(L("#장난꾸러기  #축구왕","#Prankster  #Striker","#いたずらっ子  #ストライカー"),
            L("술래를 정하기도 전에 달려 나가요.","Already running before we pick who’s it!","鬼を決める前に走り出しちゃうよ。"),
            L("축구공과 숨바꼭질","Soccer and hide-and-seek","サッカーとかくれんぼ"),
            L("가만히 기다리는 일","Waiting around","じっと待つこと"),
            L("장난을 치기 전에 한쪽 눈을 찡긋!","A wink gives the prank away!","いたずらの前にウィンク！")),
        3=>(L("#수줍은  #다정한","#Shy  #Sweet","#照れ屋  #優しい"),
            L("먼저 인사하려고 밤새 연습했어요.","Practiced saying hello all night.","一晩中あいさつの練習をしたよ。"),
            L("벚꽃잎과 다정한 칭찬","Cherry blossoms and kind words","桜の花びらとほめ言葉"),
            L("모두가 한꺼번에 쳐다볼 때","Being in the spotlight","みんなの視線が集まること"),
            L("쑥스러우면 볼이 홍시처럼 빨개져요.","Blushes pink when feeling shy.","照れるとほっぺが真っ赤に。")),
        4=>(L("#먹보  #볼주머니","#Foodie  #SnackStash","#食いしん坊  #ほお袋"),
            L("양쪽 볼에 간식 창고가 하나씩 있어요.","Each cheek has its own pantry.","左右のほっぺにおやつの倉庫があるよ。"),
            L("해바라기씨와 식후 간식","Sunflower seeds and dessert","ひまわりの種と食後のおやつ"),
            L("텅 빈 간식통","An empty snack jar","空っぽのおやつ缶"),
            L("간식을 아껴 먹느라 볼이 오물오물!","Chews slowly to savor every bite.","大事にちょっとずつもぐもぐ！")),
        5=>(L("#잠꾸러기  #느긋한","#Sleepy  #Easygoing","#ねぼすけ  #のんびり"),
            L("눈을 뜨자마자 다음 낮잠 자리를 찾아요.","Wakes up to find a new nap spot.","起きたら次の寝床を探すよ。"),
            L("폭신한 이불과 낮잠","Fluffy blankets and naps","ふかふかの布団とお昼寝"),
            L("알람 소리와 기습 장난","Alarm clocks and surprise pranks","目覚まし時計といたずら"),
            L("잠깐만 조용해도 눈이 스르르 감겨요.","A quiet moment and it’s nap time.","静かになるとすぐにすやすや。")),
        6=>(L("#발명가  #허당","#Inventor  #Forgetful","#発明家  #うっかり屋"),
            L("안경을 쓰고도 안경을 찾아요.","Looks for the glasses on that very nose.","かけたままメガネを探すよ。"),
            L("별자리와 발명 노트","Star charts and sketchbooks","星座と発明ノート"),
            L("안경에 묻은 먼지","Dust on the lenses","メガネのほこり"),
            L("좋은 생각이 떠오르면 안경이 반짝!","A bright idea makes the lenses gleam!","ひらめくとメガネがキラリ！")),
        7=>(L("#멋쟁이  #자신만만","#Stylish  #Confident","#おしゃれ  #自信満々"),
            L("매일 아침 빨간 리본부터 묶어요.","Every morning starts with a red bow.","毎朝まず赤いリボンを結ぶよ。"),
            L("꽃 장식과 사진 찍기","Flowers and photo shoots","花飾りと写真撮影"),
            L("비뚤어진 리본","A crooked bow","曲がったリボン"),
            L("착지할 때 리본이 한 번 더 폴짝!","The bow bounces after landing.","着地するとリボンもぴょん！")),
        8=>(L("#폭신폭신  #포옹왕","#Fluffy  #HugExpert","#ふわふわ  #ハグ名人"),
            L("친구들이 가장 좋아하는 베개예요.","Everyone’s favorite pillow.","みんなのお気に入りの枕だよ。"),
            L("꼭 안아 주기와 구름 구경","Big hugs and cloud watching","ハグと雲を眺めること"),
            L("친구들이 다투는 소리","Hearing friends argue","友だちのけんか"),
            L("친구가 기대면 구름 털이 폭신해져요.","Cloudy fur cushions a resting friend.","寄りかかると雲の毛がふんわり。")),
        9=>(L("#다정한  #수호천사","#Gentle  #Guardian","#優しい  #守り天使"),
            L("잠든 친구 곁에서 부채질을 해 줘요.","Fans friends to sleep with tiny wings.","小さな羽で眠る友だちをあおぐよ。"),
            L("별이 가득한 밤하늘","A sky full of stars","満天の星空"),
            L("친구가 혼자 울고 있을 때","Seeing a friend cry alone","友だちがひとりで泣くこと"),
            L("작은 날개를 파닥여 산들바람을 내요.","Tiny wings stir a gentle breeze.","羽をぱたぱた、そよ風を送るよ。")),
        10=>(L("#듬직한  #마을대장","#BigHeart  #Leader","#頼れる  #村のリーダー"),
            L("가장 큰 씨앗은 막내 몫으로 남겨요.","Saves the biggest seed for the littlest.","一番大きな種は末っ子に譲るよ。"),
            L("친구들과 황금빛 씨앗","Friends and golden seeds","仲間と金色の種"),
            L("왕관이 흘러내리는 순간","A crown slipping over the eyes","王冠がずり落ちること"),
            L("어깨를 쫙 펴면 왕관이 반짝여요!","Stands tall and the crown sparkles!","胸を張ると王冠がキラキラ！")),
        _=>throw new System.ArgumentOutOfRangeException(nameof(id))
    };
    void DrawIntro(){
        var screen=FullScreenRect;
        Box(screen.x,screen.y,screen.width,screen.height,0x23192f,0,.52f);
        Box(45,54,360,696,OutlineColor,34);
        Box(48,57,354,686,PanelColor,31);
        Label(115,70,220,48,L("햄찌 소개","Meet a Hammy","ハムの紹介"),22,InkColor);
        void Key(Rect r,string text,bool active=false)=>Chip(r.x,r.y,r.width,r.height,text,active);
        Key(IntroClose,"X");
        if(NextIntro(1)!=introId){Key(IntroArrow(-1),"<");Key(IntroArrow(1),">");}
        var details=IntroDetails(introId);
        float t=Time.unscaledTime-introStart,tap=Time.unscaledTime-heartStart;
        float blink=t%3.6f;
        var face=tap<.7f?Bowl.Ball.Face.Happy:blink<.12f&&t>.2f?Bowl.Ball.Face.Blink:Bowl.Ball.Face.Open;
        float pulse=Mathf.Clamp01(1-Mathf.Abs(t%3-.65f)*2);
        introPet.gesture=tap<.7f?Mathf.Sin(tap*Mathf.PI/.7f):pulse;
        if(introId==4||introId==9){
            float wave=Mathf.Sin(Mathf.PI*3*Mathf.Clamp01((tap<.7f?tap/.7f:t%3/1.26f)));
            introPet.gesture=wave*wave;
        }
        if(introId==5&&tap>=1&&t%4>2){
            face=Bowl.Ball.Face.Blink;
            introPet.nap=t%4-2;
        }else introPet.nap=0;
        Box(138,121,174,174,CardColor,87);
        Pic(introId,225,208,72,0,face,0,introPet);
        if(tap<1){RoomHeart(286,159,1-tap);RoomHeart(161,176,1-tap);}
        Label(73,295,CanNamePet?186:304,42,HamInfo(introId).name,23,InkColor);
        if(CanNamePet)Key(PetEdit,L("이름 변경","Rename","名前変更"));
        Label(72,337,306,29,details.tags,16,AccentColor);
        Label(68,368,314,35,details.summary,16,InkColor);
        bool ruby=introId==7;
        void Fact(float y,string title,string value){
            Box(69,y,312,ruby?56:73,CardColor,18);
            Label(77,y+(ruby?1:5),296,ruby?23:27,title,15,AccentColor);
            Label(77,y+(ruby?23:31),296,ruby?30:34,value,17,InkColor);
        }
        Fact(414,L("좋아하는 것","Loves","好きなもの"),details.likes);
        Fact(ruby?475:495,L("싫어하는 것","Dislikes","苦手なもの"),details.dislikes);
        Fact(ruby?536:576,L("특별한 행동","Little quirk","くせ"),ruby?L("친구들의 추억을 사진으로 남겨요!","Takes photos of friends!","みんなの思い出を撮るよ！"):details.quirk);
        if(ruby){
            Key(StudioKey(false),L("사진관","Studio","写真館"));
            Key(StudioKey(true),AlbumTitle);
        }
        Key(IntroPick,L("대표 햄찌로 선택","Choose as my Hammy","この子を選ぶ"),true);
    }
    void OpenProfile(){
        ranks=editing=true;
        renameMessage="";
        draft=profile.nick;
        selected=profile.icon;
    }
    void CloseProfile()=>editing=ranks=false;
    void RankInput(){
        if(introId>=0){IntroInput();return;}
        if(room!=null){RoomInput();return;}
        if(RenameInput())return;
        if(Input.GetKeyDown(KeyCode.Escape)){if(editing)CloseProfile();else ranks=false;return;}
        if(!Input.GetMouseButtonUp(0))return;
        bool Hit(int a,int b,int w,int h)=>new Rect(a,b,w,h).Contains(pointer);
        if(editing){
            if(HasAlien&&Slot(IntroCount).Contains(pointer)){alienPanel=AlienPanel.Profile;pressed=-1;return;}
            if(ProfileCookies.Contains(pointer)){cookieHelp=true;return;}
#if UNITY_EDITOR || UNITY_IOS
            if(new Rect(221,92,185,45).Contains(pointer)){OpenSeeds(false);return;}
#endif
            if(Hit(28,713,185,58)){CloseProfile();return;}
            if(Hit(296,152,110,54))draft=RandomNick();
            for(int i=0;i<IntroCount;i++)if(Slot(i).Contains(pointer)&&HasIntro(i)){
                OpenIntro(i);
                return;
            }
            if(Hit(237,713,185,58)&&!PreviewOnly&&Valid(draft)){
                if(NeedsRename)OpenRenameChoice();else SaveProfile(draft,selected);
            }
            return;
        }
        if(Hit(237,713,185,58)){ranks=false;return;}
        if(Hit(28,713,185,58)){ShowRanks(true);return;}
        if(Hit(28,88,394,54)&&weekly!=(pointer.x>225)){weekly=pointer.x>225;ShowRanks();}
        if(Hit(32,553,90,48)&&offset>0)offset-=10;
        if(Hit(328,553,90,48)&&offset+10<entries.Count)offset+=10;
    }
    bool Valid(string s)=>names.Check(s)==NicknameFilter.Result.Allowed;
    void NameField(){
#if UNITY_EDITOR || UNITY_IOS
        if(seedDialog)return;
#endif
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
        if(introId>=0){DrawIntro();return;}
        if(room!=null){DrawRoom();return;}
        if(CurrentMap!=Theme.Home)Box(11,13,428,774,OutlineColor,35);
        Box(14,16,422,768,PanelColor,32);
#if UNITY_EDITOR || UNITY_IOS
        if(seedDialog){DrawSeedDialog();return;}
#endif
        if(choosingRename){DrawRenameChoice();return;}
        if(renaming){DrawRename();return;}
        if(editing){
            Label(30,29,210,52,TMyHam,26,InkColor);DrawCookies(ProfileCookies);
        }else Label(0,29,450,49,TBoard,30,InkColor);
        Chip(28,713,185,58,editing?TCancel:loadingRanks?L("불러오는 중","Loading…","読み込み中"):TRefreshRanks);
        if(!editing)Chip(237,713,185,58,TBack,true);
        if(editing){
#if UNITY_EDITOR || UNITY_IOS
            Label(43,96,175,38,TName,20,InkColor);
            DrawProfileSeeds(221,92,true);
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
                if(open){
                    Pic(i,r.center.x,r.y+32,25);
                    Label(r.x+3,r.y+57,r.width-6,26,HamInfo(i).name,14,InkColor);
                }else Label(r.x,r.y,r.width,r.height,TLocked,16,InkColor);
            }
            DrawFriendTeaser(Slot(11));
            float gridBottom=Slot(Bowl.MaxLevel).yMax;
            float bottom=PrivacyRequired?657:707;
            bool showNotice=!PreviewOnly&&valid&&(NeedsRename||renameMessage!="");
            if(showNotice){
                bottom-=30;
                Label(32,bottom,386,30,RenameHint,15,InkColor);
            }
            float mid=(gridBottom+bottom)*.5f;
            int found=0;
            for(int i=0;i<=Bowl.MaxLevel;i++)if((VisibleMask&(1<<i))!=0)found++;
            Label(42,mid-29,366,29,L("햄찌 수집 현황","Hammy collection","ハムのコレクション")+"   "+found+" / "+(Bowl.MaxLevel+1),17,AccentColor);
            for(int i=0;i<=Bowl.MaxLevel;i++)Box(62+i*30,mid+8,26,10,i<found?ActionColor:SoftColor,5);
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
