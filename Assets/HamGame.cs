using UnityEngine;
using System.Collections.Generic;

public partial class HamGame:MonoBehaviour {
    Bowl game;
    Texture2D[,] art=new Texture2D[Bowl.Seed+1,5];
    readonly Texture2D[] gestures=new Texture2D[Bowl.MaxLevel+1];
    Font font;
    Texture2D title,soccer;
    readonly Dictionary<int,GUIStyle> styles=new Dictionary<int,GUIStyle>();
    int current,next,best,count;
    float x=225,scale,left,top,clock;
    bool paused,aim;
    enum Page { Home, Play, Options, Exit, Maps, Help, Games }
    Page page=Page.Home,back;
    bool guide,points,showHamInfo;
    int pressed=-1;
    // Keep the board in 450 x 800 coordinates. Only the surrounding UI uses extra height.
    float extraY;
    float ScoreOffset=>-.55f*extraY;
    Rect PauseButton=>new Rect(373,54+ScoreOffset,56,56);
    Rect StageBar=>new Rect(16,718+extraY,418,68);
    Rect FullScreenRect=>new Rect(-left/scale,-top/scale,Screen.width/scale,Screen.height/scale);
    Rect Row(int i,float y)=>new Rect(91,y+i*(page==Page.Home?57+.12f*extraY:page==Page.Options?55:80),268,page==Page.Options?46:page==Page.Home?49:61);
    Vector2 pointer;
    struct Pop {public float x,y,time;public string text;}
    List<Pop> pops=new List<Pop>();
    // Each requested asset is one unit. A request only counts as complete after
    // its resource has been assigned; reserve the last unit for village setup.
    sealed class StartupAssets {
        const int MaxInFlight=8;
        readonly Queue<System.Action> waiting=new();
        readonly List<(ResourceRequest request,System.Action<Object> assign)> pending=new();
        int completed;
        public void Add<T>(string path,System.Action<T> assign) where T:Object{
            waiting.Enqueue(()=>pending.Add((Resources.LoadAsync<T>(path),obj=>{
                if(!obj)Debug.LogError("Missing startup resource: "+path);
                assign((T)obj);
            })));
        }
        public bool Poll(out float fraction){
            float partialProgress=0;
            for(int i=pending.Count-1;i>=0;i--){
                var job=pending[i];
                if(!job.request.isDone){partialProgress+=job.request.progress;continue;}
                job.assign(job.request.asset);
                pending.RemoveAt(i);
                completed++;
            }
            // Limit concurrent loads so texture uploads don't monopolize a frame.
            while(waiting.Count>0&&pending.Count<MaxInFlight)waiting.Dequeue()();
            fraction=(completed+partialProgress)/(completed+pending.Count+waiting.Count+1);
            return pending.Count==0;
        }
    }
    System.Collections.IEnumerator Start(){
        Application.targetFrameRate=60;
        InitLanguage();
        title=Resources.Load<Texture2D>("Title");
        soccer=Resources.Load<Texture2D>("Soccer");
        best=PlayerPrefs.GetInt("best.v2");
        var assets=new StartupAssets();
        InitMaps(assets);
        for(int i=0;i<=Bowl.Seed;i++)
            for(int pose=0;pose<(i==Bowl.Seed?1:art.GetLength(1));pose++){
                int id=i,index=pose;
                var face=(Bowl.Ball.Face)pose;
                string path="h"+i+(pose==0?"":face.ToString());
                bool welcome=i==Bowl.Seed||(i==0&&pose<=2)||
                    (i<=5&&(face==Bowl.Ball.Face.Open||face==Bowl.Ball.Face.Happy));
                if(welcome)art[i,pose]=Resources.Load<Texture2D>(path);
                else assets.Add<Texture2D>(path,t=>art[id,index]=t);
            }
        foreach(int id in new[]{0,1,2,3,4,5,6,7,8,9})
            assets.Add<Texture2D>("gesture"+id,t=>gestures[id]=t);
        InitAudio(assets);
        PrepareLobby(assets);
        assets.Poll(out loadFraction);
        yield return null;
        // Local data is sufficient to enter the lobby. Sync continues independently.
        InitProfile();InitCookies();LoadAlien();InitQuests();
        guide=PlayerPrefs.GetInt("guide",1)!=0;
        points=PlayerPrefs.GetInt("points",1)!=0;
        showHamInfo=PlayerPrefs.GetInt("ham.showInfo",1)!=0;
        while(!assets.Poll(out loadFraction))yield return null;
        EnsureVillage();
        loadFraction=1;
        yield return null;
        loadingLobby=false;
    }
    void ResetGame(){
        page=Page.Play;
        clock=0;
        game=new Bowl();if(!Practice)BeginRank();
        game.ContactSound=ContactSound;
        game.Scored=(px,py,p)=>{
            AwardSound();
#if UNITY_EDITOR
            if(!testing){
#endif
            TrackQuestScore();
            Unlock(game.lastAward);best=Mathf.Max(game.score,best);
            PlayerPrefs.SetInt("best.v2",best);
#if UNITY_EDITOR
            }
#endif
            if(points)pops.Add(new Pop{x=px,y=py,time=Time.time,text=(game.combo>1?L(game.combo+"연쇄  ",game.combo+"x  ",game.combo+"連鎖  "):"")+"+"+p});
        };
        current=next=count=0;x=225;paused=aim=false;pops.Clear();
#if UNITY_EDITOR
        pressedStage=-1;
        if(testing)count=1;
#endif
    }
    void OnApplicationPause(bool sleep){
        if(!sleep)attendanceOnEntry=true;
        if(sleep){CancelAlienDrag();pressed=-1;paused=game!=null;aim=false;PlayerPrefs.Save();}
    }
    void Home(){
#if UNITY_EDITOR
        if(testing){ToggleTest();return;}
#endif
        game=null;paused=aim=false;page=Page.Home;
        pops.Clear();PlayerPrefs.Save();
    }
    void Options(){back=page;page=Page.Options;}
    void MenuInput(){
        int rows=page==Page.Options?7:page==Page.Home?5:page==Page.Exit?2:page==Page.Play&&!game.Over?4:3;
        float y=MenuTop();
        int target=-1;
        if(page==Page.Home){
            target=LobbyInput();
            if(target==-2)return;
        }
        else for(int i=0;i<rows;i++)if(Row(i,y).Contains(pointer))target=i;
        if(Input.GetMouseButtonDown(0))pressed=target;
        if(!Input.GetMouseButtonUp(0))return;
        int choice=pressed;pressed=-1;
        if(choice<0||choice!=target)return;
        if(page==Page.Options&&(choice==2||choice==3)){VolumeChange(choice);return;}
        Sound("Tap",.34f);
        switch(page){
            case Page.Home:
                if(choice==0)page=Page.Games;
                else if(choice==1){previewMap=CurrentMap;page=Page.Maps;}
                else if(choice==2)OpenProfile();
                else if(choice==3)Options();
                else if(choice==4)page=Page.Exit;
                else if(choice==5){helpTab=0;page=Page.Help;}
                else if(choice==6)ShowRanks();
                else if(choice==8)picnicGuide=true;
                else if(choice==9)cookieHelp=true;
                else if(choice==10)questOpen=true;
                else if(choice==11){
                    showHamInfo=!showHamInfo;
                    infoUntil=0;
                    PlayerPrefs.SetInt("ham.showInfo",showHamInfo?1:0);
                    PlayerPrefs.Save();
                }
#if UNITY_EDITOR || UNITY_IOS
                else if(choice==7)OpenSeeds(false);
#endif
                break;
            case Page.Options:
                if(choice==0)guide=!guide;
                else if(choice==1)points=!points;
                else if(choice==4){CycleLanguage();return;}
                else if(choice==5){OpenPolicy();return;}
                else {page=back;return;}
                PlayerPrefs.SetInt("guide",guide?1:0);
                PlayerPrefs.SetInt("points",points?1:0);
                PlayerPrefs.Save();
                break;
            case Page.Exit:
                if(choice==1){Home();return;}
                PlayerPrefs.Save();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#elif UNITY_IOS
                Home();
#else
                Application.Quit();
#endif
                break;
            case Page.Play:
                if(choice==0){if(game.Over)ResetGame();else paused=false;}
                else if(choice==1){if(page==Page.Play&&game.Over)ShowRanks();else Options();}
                else if(choice==2)Home();
                else ResetGame();
                break;
        }
    }
    static float StageX(int i)=>38+29*i+.78f*i*i;
#if UNITY_EDITOR
    bool testing;
    (Bowl game,Page page,Page back,bool paused,int current,int next,int count,float x,float clock) saved;
    int pressedStage=-1;
    void ToggleTest(){
        practiceMap=null;
        aim=false;pressed=pressedStage=-1;pops.Clear();
        if(!testing){
            saved=(game,page,back,paused,current,next,count,x,clock);
            testing=true;
            ResetGame();
        }else{
            (game,page,back,paused,current,next,count,x,clock)=saved;
            saved=default;
            testing=false;
        }
    }
    bool StageInput(){
        if(Input.GetMouseButtonDown(0)&&StageBar.Contains(pointer)){
            int i=0;
            while(i<Bowl.MaxLevel&&pointer.x>(StageX(i)+StageX(i+1))*.5f)i++;
            current=next=pressedStage=i;
            x=Bowl.Clamp(x,Bowl.DropWidth(i));
            aim=false;
        }
        if(pressedStage<0)return false;
        if(pointer.y<710)x=Bowl.Clamp(pointer.x,Bowl.DropWidth(current));
        if(!Input.GetMouseButton(0)&&game.cooldown<=0){
            Sound("Drop",.22f);game.Drop(current,x);
            pressedStage=-1;
        }
        return true;
    }
#endif
    // The safe area and touch positions both use a bottom-left screen origin.
    bool FitViewport(Rect area,float screenHeight){
        scale=Mathf.Min(area.width/450f,area.height/800f);
        if(!(scale>0)||!float.IsFinite(scale)){
            scale=0;
            return false;
        }
        extraY=Mathf.Clamp((area.height/scale-800)*.4f,0,90);
        left=area.center.x-225*scale;
        top=screenHeight-area.center.y-400*scale;
        return true;
    }
    Vector2 BoardPoint(Vector2 point,float screenHeight)=>
        new Vector2((point.x-left)/scale,(screenHeight-point.y-top)/scale);
    void Update(){
#if UNITY_IOS && !UNITY_EDITOR
        if(!loadingLobby)PollSeeds();
#endif
        if(!FitViewport(Screen.safeArea,Screen.height))return;
        pointer=BoardPoint(Input.mousePosition,Screen.height);
        if(loadingLobby)return;
        if(dreaming){UpdateDream();return;}
        if(royal!=Royal.None){UpdateRoyal();return;}
        if(studio!=Studio.Closed){StudioInput();return;}
        if(welcomeNaming){WelcomeNameInput();return;}
        if(giftPending){GiftInput();return;}
        UpdateQuestDay();
        if(questOpen){QuestInput();return;}
        if(alienPanel!=AlienPanel.None){AlienInput();return;}
        if(cookieHelp||petNaming){CookieInput();return;}
        if(policyOpen){PolicyInput();return;}
#if UNITY_EDITOR || UNITY_IOS
        if(seedDialog){SeedInput();return;}
#endif
#if UNITY_EDITOR
        if(DevResetInput())return;
        if(Input.GetKeyDown(KeyCode.F4))ToggleHamsterPreview();
        if(ranks&&room!=null&&Input.GetKeyDown(KeyCode.F5)){
            if(Camp||Ocean||SpaceMap)PreviewRoomEvent();
            else if(Garden)room.ShakeTree(225,true);
        }
        if(Input.GetKeyDown(KeyCode.F3))
            CycleEditorMap(Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift));
        if(!ranks&&Input.GetKeyDown(KeyCode.F2)){
            if(page!=Page.Maps||previewMap!=Theme.Upcoming)ToggleTest();
            return;
        }
#endif
        if(page==Page.Maps){MapInput();return;}
        if(page==Page.Games){GamePickerInput();return;}
        if(page==Page.Help){HelpInput();return;}
        if(page==Page.Home&&!ranks){
            EnsureVillage();
            if(picnicGuide){
                PicnicGuideInput(Input.GetMouseButtonUp(0));
                return;
            }
            if(ShowEntryAttendance())return;
        }
        if(ranks){RankInput();return;}if(Input.GetKeyDown(KeyCode.Escape)){
#if UNITY_EDITOR
            pressedStage=-1;
#endif
            pressed=-1;aim=false;
            if(page==Page.Options)page=back;
            else if(page==Page.Home)page=Page.Exit;
            else if(page==Page.Exit||game.Over)Home();
            else paused=!paused;
            return;
        }
        if(page!=Page.Play||paused||game.Over){MenuInput();return;}
        if(!paused&&!game.Over){
            clock+=Mathf.Min(.08f,Time.deltaTime);
            game.seedReady=current==Bowl.Seed;
            while(clock>=Bowl.Tick){game.Step();clock-=Bowl.Tick;}
        }
        if(game.Over){Sound("Over");if(!Practice){TrackQuest(DailyTasks.Kind.Round);GiveCookies(game.score/100);FinishRank();}}
        pops.RemoveAll(p=>Time.time-p.time>.8f);
#if UNITY_EDITOR
        if(testing&&StageInput())return;
#endif
        if(Input.GetMouseButtonDown(0)){
            if(PauseButton.Contains(pointer)){paused=true;aim=false;return;}
            aim=pointer.y>118&&pointer.y<710&&game.cooldown<=0;
        }
        if(!aim||paused||game.Over)return;
        x=Bowl.Clamp(pointer.x,Bowl.DropWidth(current));
        if(Input.GetMouseButtonUp(0)){
            Sound("Drop",.22f);game.Drop(current,x);aim=false;current=next;
            if(current==Bowl.Seed)Sound("Seed");
#if UNITY_EDITOR
            if(testing)return;
#endif
            count++;
            // 12 is divisible by every possible number of eligible levels (1..4).
            next=count==1 ? 1 : game.PickDrop(Random.Range(0,Bowl.SeedRollCount),Random.Range(0,100),Random.Range(0,12),current);
            x=Bowl.Clamp(x,Bowl.DropWidth(current));
        }
    }
    static Color C(uint rgb,float alpha=1)=>new Color((rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f,alpha);
    const uint brown=0x633b32,white=0xfff9ec,berry=0xd85b51;
    void Box(float x,float y,float w,float h,uint c,float radius=0,float opacity=1){
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,C(c,opacity),0,radius);
    }
    void Label(float x,float y,float w,float h,string s,int size,uint col=brown){
        if(string.IsNullOrEmpty(s))return;
        if(!styles.TryGetValue(size,out var style)){
            style=new GUIStyle{font=font,fontSize=Mathf.RoundToInt(size*(JP?1f:1.15f)),alignment=TextAnchor.MiddleCenter};
            styles.Add(size,style);
        }
        style.font=JP&&System.Text.RegularExpressions.Regex.IsMatch(s,"[가-힣]")?nameFont:font;
        style.normal.textColor=C(col);
        int original=style.fontSize;
        float width=style.CalcSize(new GUIContent(s)).x;
        if(width>w)style.fontSize=Mathf.Max(9,Mathf.FloorToInt(original*w/width));
        GUI.Label(new Rect(x,y,w,h),s,style);
        style.fontSize=original;
    }
    void Glint(float x,float y,float size){
        if(size<.6f)return;
        for(int i=0;i<2;i++){
            float w=size*(i==0?.26f:.13f),h=size*(i==0?1:.78f);
            uint color=i==0?0xffb024u:0xfffee2u;
            Box(x-w,y-h,2*w,2*h,color,w);
            Box(x-h,y-w,2*h,2*w,color,w);
        }
    }
    void Pic(int n,float cx,float cy,float r,float angle=0,Bowl.Ball.Face face=Bowl.Ball.Face.Open,float squash=0,Bowl.Ball actor=null,bool roomKick=false){
        var old=GUI.matrix;
        {
            // Rotate in board coordinates before applying the viewport scale and offset.
            var pivot=new Vector3(cx,cy,0);
            GUI.matrix=old*Matrix4x4.TRS(pivot,Quaternion.identity,new Vector3(1+.45f*squash,1-squash,1))
                *Matrix4x4.Rotate(Quaternion.Euler(0,0,angle));
        }
        r*=n==Bowl.Seed?1.32f:1.1f;
        var rect=new Rect(-r,-r,2*r,2*r);
        var sheet=actor==null||n==Bowl.Seed?null:gestures[n];
        bool single=n==5;
        if(sheet!=null&&(!single||(face==Bowl.Ball.Face.Open&&actor.Startled))){
            float pose=Mathf.Clamp01(actor.gesture);
            bool cheer=n==2&&face==Bowl.Ball.Face.Happy;
            if(cheer)pose=roomKick?1:Mathf.SmoothStep(0,1,Mathf.Min(actor.age,.65f-actor.age)/.14f);
            if((n==7||n==8)&&!roomKick&&face==Bowl.Ball.Face.Happy)
                pose=Mathf.SmoothStep(0,1,Mathf.Min(actor.age,.65f-actor.age)/.19f);
            int col=single?0:Mathf.RoundToInt(pose*7);
            // Specs uses columns 0–3 for glasses and 4–7 for opening the notebook.
            if(n==7&&pose>.7f)
                Glint(.24f*r,(23-17*pose)*r/64,r*.38f*Mathf.InverseLerp(.7f,1,pose));
            if(n==9&&roomKick&&face==Bowl.Ball.Face.Happy){
                Glint(.88f*r,-.52f*r, (.1f+.15f*pose)*r);
                Glint(-.93f*r,-.28f*r,(.25f-.15f*pose)*r);
            }
            if(n==6){
                int page=Mathf.RoundToInt(-actor.gesture*4);
                col=page>0?3+page:Mathf.RoundToInt(pose*3);
            }
            int row=single?0:4-(int)face;
            GUI.DrawTextureWithTexCoords(rect,sheet,new Rect((col*192+8f)/sheet.width,
                (row*192+8f)/sheet.height,176f/sheet.width,176f/sheet.height));
            if(n==2){
                // The football stays in character space and never enters the physics simulation.
                float u=cheer?0:pose;
                float unit=r/64;
                float dx=roomKick?Mathf.Clamp((450-cx)/unit-40,10,65):12;
                float bx=21+dx*u,by=32-(roomKick?Mathf.Min(43,dx):20)*u*(1.65f-.65f*u);
                GUI.matrix=GUI.matrix*Matrix4x4.TRS(new Vector3(bx*unit,by*unit),Quaternion.Euler(0,0,u*(roomKick?320:110)),Vector3.one);
                GUI.DrawTexture(new Rect(-17*unit,-17*unit,34*unit,34*unit),soccer);
            }
        }else GUI.DrawTexture(rect,art[n,(int)face]);
        if(actor!=null&&actor.gesture>0){
            float shine=r*actor.gesture;
            if(n==6)Glint(.54f*r,-.14f*r,shine*.23f);
            if(n==10){
                Glint(.32f*r,-.72f*r,shine*.16f);
                Glint(-.84f*r,-.56f*r,shine*.14f);
                Glint(.94f*r,.08f*r,shine*.11f);
            }
        }
        GUI.matrix=old;
        if(actor!=null&&actor.nap>0){
            float rise=Mathf.Sin(actor.nap*4)*2;
            Label(cx+r*.4f,cy-r-7+rise,44,28,"Zzz",16,0x775088);
        }
    }
    float MenuTop()=>page==Page.Home?404-.08f*extraY:page==Page.Exit?377:page==Page.Options?268:312;
    void Button(int i,string text,bool primary=false){
        Rect r=Row(i,MenuTop());
        bool down=pressed==i&&r.Contains(pointer);
        Box(r.x,r.y+5,r.width,r.height,SpaceMap?0x423165u:Ocean?0x114c72u:Camp?0x302b61u:Garden?(primary?0xa64365u:0xc07a8bu):primary?apricotShadow:0xda965du,24);
        if(down)r.y+=4;
        Box(r.x,r.y,r.width,r.height,SpaceMap?(primary?0xffcd89u:PanelColor):Ocean?(primary?0xffbf98u:PanelColor):Camp?(primary?0xffd581u:0xe5eaffu):Garden?(primary?0xce5079u:0xfff6f8u):primary?apricot:white,24);
        Label(r.x,r.y,r.width,r.height,text,primary?23:19,SpaceMap||Ocean?InkColor:Camp?0x383466u:primary?ActionInk:brown);
    }
    void Snack(int level,float x,float y,float r,float t){
        float cycle=Mathf.Repeat(t,3.4f);
        float chew=cycle<2.4f?Mathf.Pow(Mathf.Sin(cycle*Mathf.PI*2.5f),2):0;
        var face=cycle>2.48f&&cycle<3.05f?Bowl.Ball.Face.Happy:Bowl.Ball.Face.Open;
        Pic(level,x,y-chew*1.4f,r,0,face);
        float sy=y+r*.50f-chew*5;
        Pic(Bowl.Seed,x,sy,r*.31f,-33+chew*10);
        for(int d=-1;d<=1;d+=2){
            float px=x+d*r*.225f;
            Box(px-6,sy-4,12,11,brown,5.5f);
            Box(px-4.5f,sy-2.5f,9,8,white,4);
        }
    }
    void DrawFriends(){
        float t=Time.unscaledTime;
        Box(13,772,181,13,0xbd7141,7,.19f);
        Box(260,772,178,13,0xbd7141,7,.19f);
        // One short hop at each end of the ball's arc.
        float phase=Mathf.Repeat(t/1.15f,2);
        float u=Mathf.PingPong(phase,1);
        float hopA=Mathf.Max(0,1-25*u*u);
        float hopB=Mathf.Max(0,1-25*(1-u)*(1-u));
        Pic(3,50,746-9*hopA,35,8+6*hopA,hopA>0?Bowl.Ball.Face.Happy:Bowl.Ball.Face.Open);
        Pic(4,156,746-9*hopB,34,-9-6*hopB,hopB>0?Bowl.Ball.Face.Happy:Bowl.Ball.Face.Open);
        float bx=Mathf.Lerp(78,128,u),by=731-145*u*(1-u);
        var board=GUI.matrix;
        GUI.matrix=board*Matrix4x4.TRS(new Vector3(bx,by),Quaternion.Euler(0,0,180*u),Vector3.one);
        GUI.DrawTexture(new Rect(-15,-15,30,30),soccer);
        GUI.matrix=board;
        Snack(5,303,747,37,t);
        Snack(1,395,743,38,t*.89f+1.3f);
        Pic(Bowl.Seed,349,769,9,31);
        Pic(Bowl.Seed,359,761,8,-12);
    }
    void DrawWelcome(){
        float blink=Time.unscaledTime%3.6f;
        var eyes=blink<.045f||blink>=.145f&&blink<.19f ? Bowl.Ball.Face.Half :
            blink<.145f ? Bowl.Ball.Face.Blink : Bowl.Ball.Face.Open;
        Logo(true);
        var layout=GUI.matrix;
        GUI.matrix=layout*Matrix4x4.Translate(Vector3.down*(.42f*extraY));
        Box(79,374,292,28,0xc47d46,14,.24f);
        Pic(1,110,329,59,-13);
        Pic(2,341,328,65,12,Bowl.Ball.Face.Happy);
        Pic(0,225,293,99,0,eyes);
        Pic(Bowl.Seed,78,230,15,-55);Pic(Bowl.Seed,376,212,13,22);
        GUI.matrix=layout;
        if(loadingLobby)
        {
            GUI.matrix=layout*Matrix4x4.Translate(Vector3.up*extraY);
            DrawFriends();
            GUI.matrix=layout;
            Box(79,486,292,24,PanelColor,12);
            float fill=14+266*loadFraction;
            Box(85,491,fill,14,ActionColor,7);
            Pic(Bowl.Seed,85+fill,498,19,loadFraction*360);
            Box(119,540,212,44,PanelColor,22);
            Label(125,540,200,44,L("햄찌들이 모이는 중","Gathering hammies","ハムちゃん集合中")+"...",17,InkColor);
        }
    }
    void Dialog(){
        Box(-600,-600,1800,2000,brown,0,.5f);
        bool exit=page==Page.Exit;
        float height=exit?300:page==Page.Options?492:page==Page.Play&&!game.Over?480:430;
        Box(46,exit?255:175,358,height,0xffdfab,36);
        Box(51,exit?260:180,348,height-10,0xfff1d9,32);
        Pic(0,225,exit?252:174,43,-6);
        if(exit){
#if UNITY_IOS && !UNITY_EDITOR
            Label(50,301,350,56,TSwipe,19);
            Button(0,TOK,true);
#else
            Label(50,301,350,56,TAskExit,24);
            Button(0,TExit,true);
#endif
            Button(1,TCancel);
        }else if(page==Page.Options){
            Label(50,218,350,49,TSettings,27);
            Button(0,TGuide+"    "+(guide?TOn:TOff));
            Button(1,TPoints+"    "+(points?TOn:TOff));
            VolumeButton(2,TMusic,musicVol);
            VolumeButton(3,TEffects,soundVol);
            Button(4,"<     "+TLanguage+"     >");
            Button(5,L("개인정보처리방침","Privacy Policy","プライバシーポリシー"));
            Button(6,TBack,true);
        }else{
            Label(50,214,350,40,game.Over?TFull:TPause,25);
            if(game.Over&&!Practice){CookieIcon(192,291,12);Label(208,276,76,30,"+"+(game.score/100),16,brown);}
            Label(50,game.Over&&!Practice?246:263,350,35,ScoreText(game.score.ToString("N0")),21,berry);
            Button(0,game.Over?TAgain:TContinue,true);
            Button(1,game.Over?TRanks:TSettings);Button(2,THome);
            if(!game.Over)Button(3,TRestart);
            else {Label(50,537,350,32,TBest+"  "+best,17);Label(38,570,374,32,Practice?TPractice:resultRank,15,berry);}
        }
    }
    void OnGUI(){
        if(scale<=0)return;
        if(dreaming||royal!=Royal.None){
            if(Event.current.type==EventType.Repaint){
                GUI.matrix=Matrix4x4.TRS(new Vector3(left,top),Quaternion.identity,new Vector3(scale,scale,1));
                room=village;
                try{DrawRoom(true);}finally{room=null;}
            }
            return;
        }
        if(studio!=Studio.Closed){
            if(Event.current.type==EventType.Repaint){
                GUI.matrix=Matrix4x4.TRS(new Vector3(left,top),Quaternion.identity,new Vector3(scale,scale,1));
                DrawStudio();
            }
            return;
        }
#if UNITY_EDITOR
        if(resetOpen){
            if(Event.current.type==EventType.Repaint){
                GUI.matrix=Matrix4x4.TRS(new Vector3(left,top),Quaternion.identity,new Vector3(scale,scale,1));
                DrawDevReset();
            }
            return;
        }
#endif
        if(!loadingLobby&&welcomeNaming){
            GUI.matrix=Matrix4x4.TRS(new Vector3(left,top),Quaternion.identity,new Vector3(scale,scale,1));
            DrawWelcomeName();
            return;
        }
        if(!loadingLobby&&giftPending){
            if(Event.current.type==EventType.Repaint){
                GUI.matrix=Matrix4x4.TRS(new Vector3(left,top),Quaternion.identity,new Vector3(scale,scale,1));
                DrawWelcomeGift();
            }
            return;
        }
        if(questOpen){
            if(Event.current.type==EventType.Repaint){
                GUI.matrix=Matrix4x4.TRS(new Vector3(left,top),Quaternion.identity,new Vector3(scale,scale,1));
                DrawQuestPanel();
            }
            return;
        }
        if(alienPanel!=AlienPanel.None){
            GUI.matrix=Matrix4x4.TRS(new Vector3(left,top),Quaternion.identity,new Vector3(scale,scale,1));
            DrawAlienPanel();return;
        }
        if(cookieHelp||petNaming){GUI.matrix=Matrix4x4.TRS(new Vector3(left,top),Quaternion.identity,new Vector3(scale,scale,1));DrawCookiePanel();return;}
        if(Event.current.type!=EventType.Repaint){
            if(ranks&&editing&&introId<0&&!renaming&&!choosingRename&&room==null){GUI.matrix=Matrix4x4.TRS(new Vector3(left,top),Quaternion.identity,new Vector3(scale,scale,1));NameField();}
            return;
        }
        Box(0,0,Screen.width,Screen.height,SpaceMap?0x181640u:Ocean?0x16577au:Camp?0x22234cu:Garden?0xffd7e3u:0xffdba4u);
        GUI.matrix=Matrix4x4.TRS(new Vector3(left,top),Quaternion.identity,new Vector3(scale,scale,1));
        if(policyOpen){DrawPolicy();return;}
        if(!loadingLobby&&!ranks&&game==null&&page!=Page.Help&&page!=Page.Maps&&page!=Page.Games){
            DrawLobby();
            if(page!=Page.Home)Dialog();
#if UNITY_EDITOR || UNITY_IOS
            if(seedDialog)DrawSeedDialog();
#endif
            return;
        }
        if(CurrentMap==Theme.Upcoming)DrawUpcomingSky();
        else if(SpaceMap){GUI.DrawTexture(FullScreenRect,spaceSky,ScaleMode.ScaleAndCrop);SpaceStars(0);}
        else if(Ocean){
            GUI.DrawTexture(FullScreenRect,oceanSky,ScaleMode.ScaleAndCrop);
            if(game==null&&!ranks)OceanLife(false);
        }
        else if(Camp){GUI.DrawTexture(FullScreenRect,campSky,ScaleMode.ScaleAndCrop);NightLights(false);}
        else if(Garden)DrawGarden();
        else for(int i=-600;i<1200;i+=44){
            Box(i,-600,22,2000,white,0,.23f);Box(-600,i,1800,22,white,0,.23f);
        }
        if(loadingLobby){DrawWelcome();return;}
        if(ranks){DrawRanks();return;}
        if(page==Page.Help){DrawHelp();return;}
        if(game==null){
            if(page==Page.Maps)DrawMaps();
            else if(page==Page.Games)DrawGamePicker();
            else if(page!=Page.Home)Dialog();
            return;
        }
        Logo(false);
        var boardMatrix=GUI.matrix;
        GUI.matrix=boardMatrix*Matrix4x4.Translate(Vector3.up*ScoreOffset);
        Box(20,58,337,56,SpaceMap?0x8166d6u:Ocean?0x197e94u:Camp?0x68679eu:Garden?0xc27691u:0xe39f66u,21);Box(20,54,337,56,SpaceMap||Ocean?PanelColor:Camp?0xebefffu:white,21);
        Label(26,57,106,20,TScore,13,berry);Label(26,74,106,32,game.score.ToString("N0"),22);
        Label(134,57,102,20,TBest,13,berry);Label(134,74,102,32,best.ToString("N0"),21);
        Label(238,58,62,46,TNext,15);Pic(next,321,82,20);
        Box(373,59,56,56,SpaceMap?0x382465u:Ocean?0x164260u:Camp?0x39366bu:Garden?0xa64365u:apricotShadow,22);Box(373,54,56,56,SpaceMap||Ocean?ActionColor:Camp?0x7571bbu:Garden?0xce5079u:apricot,22);
        uint pauseInk=CurrentMap==Theme.Home?apricotInk:white;
        Box(391,71,7,22,pauseInk,3);Box(404,71,7,22,pauseInk,3);
        GUI.matrix=boardMatrix;
        Box(15,131,420,574,SpaceMap?0x473687u:Ocean?0x165a80u:Camp?0x534f93u:Garden?0xaf5373u:0xbe7149u,30);Box(15,126,420,574,SpaceMap?0xb49bffu:Ocean?0x5bd8cfu:Camp?0x96c5edu:Garden?0xed91aeu:0xeb995du,30);
        if(SpaceMap)GUI.DrawTexture(new Rect(24,135,402,555),spaceBowl);
        else if(Ocean){
            GUI.DrawTexture(new Rect(24,135,402,555),oceanBowl);
            if(!paused&&!game.Over)OceanLife(true);
        }else if(Camp){
            GUI.DrawTexture(new Rect(24,135,402,555),campBowl);
            if(!paused&&!game.Over)NightLights(true);
        }else if(Garden){
            GUI.DrawTexture(new Rect(24,135,402,555),gardenBowl);
            if(!paused&&!game.Over)Petals(true);
        }else{
            Box(24,135,402,555,0xfff6dc,22);
            for(int i=0;i<10;i++)Box(26+i*40,653+(i%3)*7,39,24,0xfce6bb,12);
        }
        for(int i=30;i<420;i+=20)Box(i,231,11,3,game.danger>0?berry:SpaceMap?0x7863ccu:Ocean?0x4d9baeu:Camp?0x928dc4u:0xe8af87u,1);
        if(game.danger>0)Box(25,230,400*game.danger/1.6f,5,berry,2);
        if(count==0){
            Pic(0,154,391,27,-12);Label(185,367,30,48,"+",24);
            Pic(0,246,391,27,12);Label(278,367,28,48,">",22);Pic(1,340,391,35);
            Label(25,445,400,34,TDrop,20);
            Label(25,481,400,28,TMatch,15,0xa56b4a);
        }
        float blend=game.Over?1f:clock/Bowl.Tick;
        foreach(var a in game.balls){
            float px=Mathf.Lerp(a.prevX,a.visualX,blend);
            float py=Mathf.Lerp(a.prevY,a.y,blend);
            float tilt=Mathf.Lerp(a.prevAngle,a.angle,blend);
            float squeeze=Mathf.Lerp(a.prevSquash,a.squash,blend);
            a.Stabilize(ref px,ref py,ref tilt,ref squeeze);
            Pic(a.level,px,py,a.R*(1+.08f*Mathf.Sin(Mathf.Min(1,a.age*5)*Mathf.PI)),tilt,a.Eyes,squeeze,a);
            if(a.level==9&&a.Eyes==Bowl.Ball.Face.Happy)DreamFeathers(px,py,a.R,a.age/.65f);
            if(a.level==8&&a.Eyes==Bowl.Ball.Face.Happy){
                float u=a.age/.65f;
                float size=12*Mathf.Sin(Mathf.PI*u);
                if(size>.5f)for(int i=0;i<3;i++){
                    float cx=px+(i-1)*a.R*(.65f+.55f*u);
                    float cy=py-a.R*(i==1?1:.55f)-26*u;
                    Box(cx-size,cy,size*2,size,0xd5ecff,size*.5f,1-u);
                    Box(cx-size*.6f,cy-size*.55f,size*1.2f,size*1.2f,white,size*.6f,1-u);
                }
            }
            if(a.level==6&&a.Eyes==Bowl.Ball.Face.Happy){
                float u=a.age/.65f;
                float lightY=py-a.R-10-16*u;
                float glow=Mathf.Clamp01(Mathf.Min(u,1-u)*6);
                Box(px-6,lightY+4,12,10,OutlineColor,4,glow);
                Box(px-11,lightY-11,22,21,OutlineColor,10,glow);
                Box(px-8,lightY-8,16,16,0xffdd42,8,glow);
                Box(px-5,lightY-5,5,5,white,2,glow);
                Box(px-3,lightY+9,6,2,white,1,glow);
                Glint(px-16,lightY-6,6*glow);
                Glint(px+15,lightY-10,5*glow);
            }
            if(a.level==3&&a.Eyes==Bowl.Ball.Face.Happy)
                RoomHeart(px+.55f*a.R,py-a.R,1.12f*(1-a.age/.65f));
        }
        if(game.cooldown<=0&&!game.Over){
            float end=guide?game.LandingY(current,x):0;
            if(guide)for(float y=206;y<end&&(aim||game.balls.Count>0);y+=15)Box(x-2,y,4,6,0xd49165,2);
            Pic(current,x,170,Mathf.Min(35,Bowl.Size[current]));
        }
        if(points)foreach(var p in pops)Label(Mathf.Clamp(p.x,70,380)-70,p.y-30-(Time.time-p.time)*57,140,32,p.text,21,berry);
        GUI.matrix=boardMatrix*Matrix4x4.Translate(Vector3.up*extraY);
        Box(16,718,418,68,SpaceMap||Ocean?PanelColor:white,23);
#if UNITY_EDITOR
        if(testing){
            float half=14+current*.72f;
            Box(StageX(current)-half,724,2*half,56,0xffdaa3,16);
            Box(8,6-2*extraY,94,40,PanelColor,18);
            Label(8,6-2*extraY,94,40,L("초기화 F6","Reset F6","リセット F6"),14,AccentColor);
        }
#endif
        if(count==0){
            Pic(Bowl.Seed,74,752,18);Label(97,718,310,68,TSeed,17);
        }else for(int i=0;i<=Bowl.MaxLevel;i++)Pic(i,StageX(i),751,12+i*.86f);
        GUI.matrix=boardMatrix;
        if(paused||game.Over)Dialog();
    }
}
