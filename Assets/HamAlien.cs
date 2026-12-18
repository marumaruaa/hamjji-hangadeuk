using UnityEngine;

public partial class HamGame {
    const string AlienKey="ham.alien.name";
    enum AlienPanel { None, Invite, Name, Profile }
    AlienPanel alienPanel;
    string alienName="",alienDraft="";
    bool HasAlien=>alienName.Length>0;
    bool alienTouched,alienHeld;
    float alienPressTime,alienRestUntil,alienHeart;
    void CancelAlienDrag(){
        alienHeld=alienTouched=false;
        if(room!=null)room.visitorHeld=false;
    }
    void MoveAlien(){
        float px=pointer.x,py=pointer.y-RoomTop;
        bool release=Input.GetMouseButtonUp(0);
        alienPos=new Vector2(Mathf.Clamp(px,35,415),Mathf.Clamp(py-(release?0:44),56,535));
        if(release){
            var target=room.Nearest(px,py);
            if(target!=null){
                target.Delight();alienHeart=1.1f;
                alienPos=new Vector2(target.x+(target.x<225?60:-60),Mathf.Clamp(target.y-target.lift-22,106,490));
                AlienSay(AlienFriendWords(target.id));
            }
            alienRestUntil=alienClock+3;
            Sound("Land",.36f);
        }
        if(release||!Input.GetMouseButton(0))CancelAlienDrag();
    }
    float alienClock,alienSpeech,alienNext;
    int alienTarget,alienTap,alienGreeting;
    float nextAlienChat;
    string alienLine="";
    Vector2 alienPos=new Vector2(228,270);
    bool AlienTalking=>HasAlien&&alienSpeech>0;
    Rect AlienNo=>new Rect(53,521,167,55);
    Rect AlienYes=>new Rect(230,521,167,55);
    Rect AlienRoll=>new Rect(304,365,79,53);
    Rect AlienClose=>new Rect(111,521,228,55);
    void LoadAlien(){
        alienName=PlayerPrefs.GetString(AlienKey,"");
        if(names.Check(alienName,true)!=NicknameFilter.Result.Allowed)alienName="";
        CancelAlienDrag();alienRestUntil=alienHeart=0;alienSpeech=alienNext=alienClock=0;alienTarget=alienTap=alienGreeting=0;nextAlienChat=5;
        alienPos=new Vector2(228,270);
    }
    void RollAlien(){
        int start=Random.Range(0,5);
        for(int i=0;i<5;i++){
            string name=((start+i)%5) switch {
                0=>L("뿌꾸","Puku","ぷく"),1=>L("삐리","Piri","ぴり"),
                2=>L("별콩","Nova","ほしまめ"),3=>L("루루","Lulu","るる"),
                _=>L("몽글","Momo","もも")
            };
            if(name!=alienDraft&&names.Check(name,true)==NicknameFilter.Result.Allowed){alienDraft=name;return;}
        }
    }
    bool StepAlienRoom(){
        bool visiting=SpaceMap&&room.eventTime>0;
        float before=room.eventTime;
        room.hasVisitor=HasAlien;
        room.visitorHeld=alienTouched;
        StepCookieRoom();
        if(visiting&&room.skyEvent==RoomLife.SkyEvent.Parcel&&before>5&&room.eventTime<=5)
            OpenSpaceParcel();
        if(visiting&&room.eventTime<=0&&!HasAlien){
            pressed=-1;pressedPet=null;infoUntil=0;
            alienPanel=AlienPanel.Invite;
            return true;
        }
        if(!HasAlien)return false;
        float dt=Mathf.Min(Time.deltaTime,.05f);
        alienClock+=dt;alienHeart=Mathf.Max(0,alienHeart-dt);alienSpeech=Mathf.Max(0,alienSpeech-dt);
        if(room.eventTime>0){CancelAlienDrag();alienSpeech=0;return false;}
        if(room.held!=null||pressedPet!=null||pressed>=0)return false;
        var center=new Vector2(alienPos.x,RoomTop+alienPos.y);
        if(Input.GetMouseButtonDown(0)){
            alienTouched=Vector2.Distance(pointer,center)<34;
            alienPressTime=Time.unscaledTime;
        }
        if(alienTouched){
            if(!alienHeld&&Input.GetMouseButton(0)&&Time.unscaledTime-alienPressTime>=.3f){
                alienHeld=true;alienSpeech=infoUntil=0;
                Sound("Tap",.3f,1.25f);
            }
            if(alienHeld){MoveAlien();return true;}
            if(Input.GetMouseButtonUp(0)){
                alienTouched=false;
                if(Vector2.Distance(pointer,center)<46){
                    AlienSay(AlienTapWords());
                    Sound("Squeak",.3f,1.32f);
                }
            }else if(!Input.GetMouseButton(0))alienTouched=false;
            return true;
        }
        if(room.pets.Count==0||AlienTalking||alienClock<alienRestUntil)return false;
        if(alienClock>=alienNext){
            alienTarget=(alienTarget+1)%room.pets.Count;
            alienNext=alienClock+6;
        }
        var friend=room.pets[alienTarget%room.pets.Count];
        float side=friend.x<225?1:-1;
        var goal=new Vector2(friend.x+side*62,friend.y-51+9*Mathf.Sin(alienClock*2));
        foreach(var pet in room.pets){
            var delta=goal-new Vector2(pet.x,pet.y-pet.lift);
            float gap=pet.radius+31-delta.magnitude;
            if(gap>0)goal+=delta.normalized*gap;
        }
        goal.x=Mathf.Clamp(goal.x,39,411);goal.y=Mathf.Clamp(goal.y,98,451);
        alienPos=Vector2.MoveTowards(alienPos,goal,dt*79);
        if(alienNext-alienClock>3&&Vector2.Distance(alienPos,goal)<10){
            friend.Delight();alienNext=alienClock+2.9f;
            if(alienClock>=nextAlienChat&&room.speaker==null&&infoUntil<=Time.unscaledTime)
                AlienSay(AlienFriendWords(friend.id));
        }
        return false;
    }
    void AlienSay(string words){
        alienLine=words;alienSpeech=3f;infoUntil=0;
        nextAlienChat=alienClock+15;
    }
    string AlienFriendWords(int id){
        switch(alienGreeting++%4){
            case 0:return L("이 털뭉치들 귀여워!","So many cute fluffballs!","もふもふでかわいい！");
            case 1:return L("왜 얘들은 안테나가 없지?","Where are their antennas?","どうしてアンテナがないの？");
            case 2:return L("나도 햄찌어 배웠어! 찍찍!","I speak Hamster! Squeak!","ハム語を覚えたよ！ちゅっ！");
            default:return id>=7?L("저 친구는 왜 이렇게 커?","How did you get so big?","なんでそんなに大きいの？"):
                L("나도 이제 햄찌 가족이지?","Am I a hammy now too?","ぼくもハムの仲間だよね？");
        }
    }
    string AlienTapWords(){
        switch(alienTap++%10){
            case 0:return L("지구인! 오늘도 왔구나!","Earthling! You're back!","地球人！今日も来たね！");
            case 1:return L("지구인도 합쳐지면 커져?","Do Earthlings grow when they merge?","地球人も合体すると大きくなる？");
            case 3:return L("지구인! 내 안테나 만져볼래?","Want to touch my antennas?","地球人！アンテナに触ってみる？");
            case 4:return L("삐리릭… 장난이야!","Beep! Just kidding!","ピピッ…なんてね！");
            case 5:return L("지구인은 왜 잠을 자?","Why do Earthlings sleep?","地球人はどうして眠るの？");
            case 6:return L("우주에서 제일 좋은 친구야!","Best friend in the universe!","宇宙一の友だちだよ！");
            case 8:return L("이 행성의 쿠키는 맛있어!","This planet has great cookies!","この星のクッキー、おいしい！");
            case 9:return L("여기가 내 두 번째 고향이야.","This is my second home.","ここは第二のふるさとだよ。");
        }
        return CurrentMap switch {
            Theme.Garden=>L("꽃잎이 내 별 같아!","Petal stars!","花びらがお星さまみたい！"),
            Theme.Camp=>L("작은 별이 날아다녀!","Tiny flying stars!","小さな星が飛んでる！"),
            Theme.Ocean=>L("물고기야, 같이 놀자!","Hi, little fish!","お魚さん、遊ぼう！"),
            Theme.Space=>L("저기, 내 고향이야!","That's my star!","あれがぼくの星だよ！"),
            _=>L("지구인! 쿠키 먹자!","Earthling! Cookie time!","地球人！クッキー食べよう！")
        };
    }
    void DrawAlienFriend(){
        float x=alienPos.x,y=RoomTop+alienPos.y;
        Box(x-18,y+31,36,7,0x412f65,4,.18f);
        AlienArt(x,y+3*Mathf.Sin(alienClock*3),alienHeld?31:25,AlienTalking||alienHeld);
        if(alienHeart>0)RoomHeart(x+26,y-22,alienHeart);
        if(!AlienTalking)return;
        float w=Mathf.Clamp(24+alienLine.Length*(EN?9f:17f),188,318);
        float leftX=Mathf.Clamp(x-w/2,8,442-w);
        float bubbleY=alienPos.y<106?y+34:y-98;
        Box(leftX,bubbleY,w,55,PanelColor,18);
        Label(leftX+6,bubbleY+1,w-12,24,alienName,13,AccentColor);
        Label(leftX+6,bubbleY+23,w-12,28,alienLine,15,InkColor);
        Glint(x+16,y-27,7);
    }
    Texture2D alienOpen,alienBlink,alienHappy;
    void AlienArt(float x,float y,float r,bool happy){
        var pose=happy?alienHappy:Time.unscaledTime%3.7f<.12f?alienBlink:alienOpen;
        float half=r*1.1f;
        GUI.DrawTexture(new Rect(x-half,y-half,half*2,half*2),pose);
    }
    void AlienInput(){
        bool profileView=alienPanel==AlienPanel.Profile;
        bool naming=alienPanel==AlienPanel.Name;
        int hit=profileView?(AlienClose.Contains(pointer)?0:-1):
            AlienNo.Contains(pointer)?0:AlienYes.Contains(pointer)?1:
            naming&&AlienRoll.Contains(pointer)?2:-1;
        if(Input.GetMouseButtonDown(0))pressed=hit;
        if(Input.GetKeyDown(KeyCode.Escape)){
            alienPanel=naming?AlienPanel.Invite:AlienPanel.None;pressed=-1;return;
        }
        if(!Input.GetMouseButtonUp(0))return;
        int choice=pressed;pressed=-1;
        if(choice<0||choice!=hit)return;
        if(choice==2){RollAlien();return;}
        if(choice==0){alienPanel=naming?AlienPanel.Invite:AlienPanel.None;return;}
        if(!naming){
            alienPanel=AlienPanel.Name;
            RollAlien();Sound("Tap");return;
        }
        if(names.Check(alienDraft,true)!=NicknameFilter.Result.Allowed)return;
        alienName=alienDraft;
        PlayerPrefs.SetString(AlienKey,alienName);PlayerPrefs.Save();
        alienPanel=AlienPanel.None;
        AlienSay(L("지구인, 내 이름 지어줘서 고마워.","Thanks for naming me, Earthling!","地球人、名前をつけてくれてありがとう。"));
        alienPos=new Vector2(225,274);Sound("Squeak",.35f,1.3f);
    }
    void DrawAlienPanel(){
        bool naming=alienPanel==AlienPanel.Name;
        bool paint=Event.current.type==EventType.Repaint;
        void Key(Rect b,string text,bool active=false)=>Chip(b.x,b.y,b.width,b.height,text,active);
        if(paint){
            if(ranks)DrawRanks();else DrawLobby();
            Box(-600,-600,1800,2000,0x191332,0,.6f);
            Box(31,182,388,428,OutlineColor,32);
            Box(35,186,380,420,PanelColor,29);
            AlienArt(225,201+4*Mathf.Sin(Time.unscaledTime*3),59,naming||HasAlien);
            Glint(137,179,11);Glint(317,216,15);
            if(alienPanel==AlienPanel.Profile){
                Label(52,269,346,48,alienName,26,InkColor);
                Label(52,318,346,34,L("특별한 친구 · 은하수 놀이터","Special friend · Galaxy Playground","特別な友だち · 銀河の遊び場"),16,AccentColor);
                Label(52,365,346,35,L("먼 은하에서 놀러 온 호기심 많은 친구예요.","A curious visitor from a distant galaxy.","遠い銀河から来た好奇心いっぱいの友だち。"),16,InkColor);
                Label(52,408,346,35,L("좋아하는 것 · 반짝이는 별과 쿠키","Loves twinkling stars and cookies","好きなもの · 星とクッキー"),16,InkColor);
                Label(52,451,346,35,L("톡 눌러 대화하고 길게 눌러 옮겨 보세요!","Tap to chat or hold and drag!","タップでお話、長押しで移動！"),15,AccentColor);
                Key(AlienClose,TBack,true);return;
            }
            if(!naming){
                Label(50,279,350,44,L("안녕, 지구인!","Hi, Earthling!","やあ、地球人！"),24,AccentColor);
                Label(50,341,350,35,L("멀리서 보니까 여기가 정말 재밌어 보여서…","It looked so fun here from my star…","遠くから見てたら、すごく楽しそうで…"),16,InkColor);
                Label(50,393,350,52,L("나도 여기서 놀아도 돼?","Can I play here too?","ぼくもここで遊んでいい？"),22,InkColor);
                Key(AlienNo,L("다음에 또 와!","Maybe next time","また今度ね！"));
                Key(AlienYes,L("당연하지!","Of course!","もちろん！"),true);return;
            }
            Label(50,266,350,46,L("정말? 고마워!","Really? Thank you!","ほんと？ありがとう！"),22,AccentColor);
            Label(50,311,350,43,L("내 이름도 지어줄래?","Will you give me a name?","名前をつけてくれる？"),19,InkColor);
            Box(65,365,230,53,CardColor,16);Key(AlienRoll,TRandom);
        }
        if(!naming)return;
        var style=new GUIStyle{font=nameFont,fontSize=21,alignment=TextAnchor.MiddleCenter};
        style.normal.textColor=style.hover.textColor=style.active.textColor=style.focused.textColor=C(InkColor);
        alienDraft=GUI.TextField(new Rect(70,365,220,53),alienDraft,8,style);
        if(!paint)return;
        bool valid=names.Check(alienDraft,true)==NicknameFilter.Result.Allowed;
        Label(50,424,350,37,valid?L("이름을 지어 주면 모든 맵에서 함께 놀아요!","We'll play together on every map!","どのマップでも一緒に遊べるよ！"):
            L("사용할 수 있는 이름을 1~8자로 적어 주세요.","Choose an allowed name (1–8 characters).","使える名前を1〜8文字で入力してね。"),15,AccentColor);
        Label(50,462,350,31,L("이름은 이 기기에 저장돼요.","Saved on this device.","この端末に保存されるよ。"),14,InkColor);
        Key(AlienNo,TBack);Key(AlienYes,L("친구 되기","Be friends","友だちになる"),valid);
    }
}
