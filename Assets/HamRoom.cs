using UnityEngine;

public partial class HamGame {
    RoomLife room;
    RoomLife village;
    Theme villageMap;
    int villageMask;
    bool loadingLobby=true;
    float loadFraction,infoUntil;
    Texture2D villageArt,lobbyMapIcon,lobbySettingsIcon,lobbyExitIcon;
    Texture2D lobbyCrownIcon,lobbyHelpIcon;

    string RoomPath=>SpaceMap?"SpaceRoom":Ocean?"OceanRoom":Camp?"CampRoom":Garden?"GardenRoom":"HamRoom";
    void PrepareLobby(StartupAssets assets){
        for(int n=0;n<spaceGuests.Length;n++){
            int id=n;
            assets.Add<Texture2D>("SpaceGuest"+id,t=>spaceGuests[id]=t);
        }
        assets.Add<Texture2D>("AlienHam",t=>alienOpen=t);
        assets.Add<Texture2D>("AlienHamBlink",t=>alienBlink=t);
        assets.Add<Texture2D>("AlienHamHappy",t=>alienHappy=t);
        assets.Add<Texture2D>("LobbyMap",t=>lobbyMapIcon=t);
        assets.Add<Texture2D>("LobbySettings",t=>lobbySettingsIcon=t);
        assets.Add<Texture2D>("LobbyExit",t=>lobbyExitIcon=t);
        assets.Add<Texture2D>("LobbyCrown",t=>lobbyCrownIcon=t);
        assets.Add<Texture2D>("RoyalBare",t=>royalBare=t);
        assets.Add<Texture2D>("LobbyHelp",t=>lobbyHelpIcon=t);
        assets.Add<Texture2D>("RoomWalk",t=>roomWalk=t);
        assets.Add<Texture2D>(RoomPath,t=>roomArt=t);
        if(Garden){
            assets.Add<Texture2D>("PicnicDuck",t=>picnicDuck=t);
            assets.Add<Texture2D>("PicnicSwing",t=>picnicSwing=t);
            assets.Add<Texture2D>("PicnicFlower",t=>picnicFlower=t);
        }
        if(Ocean)assets.Add<Texture2D>("OceanWhale",t=>whale=t);
    }
    void EnsureVillage(){
        if(village!=null&&villageMap==CurrentMap&&villageMask==VisibleMask&&roomArt==villageArt)return;
        if(village==null||villageMap!=CurrentMap)ResetPicnicGuide();
        CancelAlienDrag();villageMap=CurrentMap;villageMask=VisibleMask;
        if(village!=null||!roomArt)LoadRoomArt();
        villageArt=roomArt;
        village=new RoomLife(villageMask,System.Environment.TickCount);
        village.SetActivities(Garden,Camp,Ocean,SpaceMap);
        pressedPet=null;infoUntil=0;pressed=-1;
    }
    Rect LobbyRect(int id){
        float y=5+RoomHeaderOffset,bottom=724-RoomHeaderOffset;
        return id switch {
            0=>new Rect(105,bottom,240,68),
            1=>new Rect(16,bottom,72,68),
            2=>new Rect(14,y,177,54),
            3=>new Rect(382,y,54,54),
            4=>new Rect(362,bottom,72,68),
            5=>new Rect(387,y+61,44,44),
            6=>new Rect(14,y+61,44,44),
            8=>new Rect(164,y+61,119,44),
            11=>new Rect(287,y+61,44,44),
            10=>new Rect(335,y+61,46,44),
            9=>new Rect(62,y+61,98,44),
#if UNITY_EDITOR || UNITY_IOS
            7=>new Rect(201,y,170,54),
#endif
            _=>default
        };
    }
    const float LobbyHoldSeconds=.5f;
    float lobbyPressStart;
    bool lobbyPressCancelled;
    bool LobbyLongPress=>Time.unscaledTime-lobbyPressStart>=LobbyHoldSeconds;
    int LobbyButtonInput(int hit){
        if(Input.GetMouseButtonDown(0)){
            lobbyPressStart=Time.unscaledTime;
            lobbyPressCancelled=false;
            return hit;
        }
        if(hit!=pressed)lobbyPressCancelled=true;
        if(Input.GetMouseButtonUp(0))
            return lobbyPressCancelled||LobbyLongPress?-1:hit;
        if(!Input.GetMouseButton(0))pressed=-1;
        return -2;
    }
    string LobbyTip(int id)=>id switch {
        0=>L("햄찌와 함께할 놀이를 골라요","Choose a game to play.","ハムと遊ぶゲームを選ぼう"),
        1=>L("맵을 구경하고 다른 장소로 떠나요","Preview maps and choose a destination.","マップを選んでお出かけしよう"),
        2=>L("내 햄찌와 닉네임을 관리해요","Manage your hammies and nickname.","ハムやニックネームを管理するよ"),
        3=>L("소리와 언어 등 게임 설정을 바꿔요","Adjust sound, language and more.","音や言語などを設定するよ"),
        4=>L("게임 종료 안내를 열어요","View exit options.","ゲーム終了の案内を開くよ"),
        5=>L("게임 방법과 쿠키 사용법을 알아봐요","Learn how to play and use cookies.","遊び方やクッキーの使い方を見よう"),
        6=>L("전체 순위와 이번 주 순위를 확인해요","See all-time and weekly rankings.","総合と週間ランキングを見るよ"),
        7=>L("씨앗 상점을 열어 충전해요","Open the seed shop to get more seeds.","ショップで種を買えるよ"),
        8=>L("이 맵에서 즐길 수 있는 놀이를 알아봐요","See what you can do on this map.","このマップの遊び方を見るよ"),
        9=>L("햄찌쿠키 보유량과 사용처를 확인해요","Check your cookies and how to use them.","クッキーの数と使い道を見るよ"),
        10=>L("오늘의 부탁과 출석 보상을 확인해요","Check quests and daily rewards.","今日のお願いと出席ボーナスを確認"),
        11=>showHamInfo?L("짧게 누르면 햄찌 설명을 숨겨요","Tap to hide hamster info.","タップでハムの説明を隠すよ"):
            L("짧게 누르면 햄찌 설명을 다시 보여줘요","Tap to show hamster info.","タップでハムの説明を表示するよ"),
        _=>""
    };
    void DrawLobbyTip(){
#if UNITY_EDITOR || UNITY_IOS
        if(seedDialog)return;
#endif
        if(pressed<0||pressed>11||lobbyPressCancelled||!LobbyLongPress||!Input.GetMouseButton(0))return;
        var r=LobbyRect(pressed);
        if(!r.Contains(pointer))return;
        bool above=r.center.y>400;
        float x=Mathf.Clamp(r.center.x-166,9,109);
        float y=above?r.y-76:r.yMax+22;
        float tail=Mathf.Clamp(r.center.x,x+22,x+310);
        Box(x,y+4,332,54,0x281630,24,.18f);
        for(int i=0;i<2;i++){
            float inset=i*2;
            uint color=i==0?OutlineColor:PanelColor;
            Box(x+inset,y+inset,332-2*inset,54-2*inset,color,24-inset);
            for(int j=0;j<10;j++){
                float half=11-j-inset;
                if(half>0)Box(tail-half,(above?y+51+j:y+1-j),2*half,2,color);
            }
        }
        Label(x+12,y,308,54,LobbyTip(pressed),16,InkColor);
    }
    int LobbyInput(){
        EnsureVillage();
        // Room drawing and activities share a context with the profile's room.
        room=village;
        try{
#if UNITY_EDITOR
            if(Input.GetKeyDown(KeyCode.F5)){
                if(Garden)room.ShakeTree(225,true);
                else if(Camp||Ocean||SpaceMap)PreviewRoomEvent();
            }
#endif
            if(TryRoyalIdle()||TryDreamIdle()||StepAlienRoom())return -2;
            int hit=-1;
            for(int i=0;i<=11;i++)if((i!=8||CurrentMap!=Theme.Home)&&LobbyRect(i).Contains(pointer))hit=i;
            if(pressed>=0||Input.GetMouseButtonDown(0)&&hit>=0)return LobbyButtonInput(hit);
            if(room.eventTime>0){pressedPet=null;return -2;}
            bool up=Input.GetMouseButtonUp(0);
            if(CurrentMap==Theme.Home||!PicnicInput(up)){
                if(up&&QuestPetTap(pointer.x,pointer.y-RoomTop))Sound("Squeak",.28f);
            }
            if(showHamInfo&&up&&room.focus!=null)
                infoUntil=room.Nearest(pointer.x,pointer.y-RoomTop)==room.focus?Time.unscaledTime+3:0;
            return -2;
        }finally{room=null;}
    }
    void DrawRoomEdges(Rect b){
        // Preserve the room's aspect ratio and use the map sky outside its playable area.
        Texture2D sky=SpaceMap?spaceSky:Ocean?oceanSky:Camp?campSky:Garden?gardenSky:null;
        if(sky){
            GUI.DrawTexture(b,sky,ScaleMode.ScaleAndCrop);
            Box(b.x,b.y,b.width,b.height,CardColor,0,.12f);
        }else{
            Box(b.x,b.y,b.width,b.height,0xffdba4);
            for(float x=b.x;x<b.xMax;x+=44)Box(x,b.y,22,b.height,white,0,.22f);
            for(float y=b.y;y<b.yMax;y+=44)Box(b.x,y,b.width,22,white,0,.22f);
        }
        Box(-4,RoomTop-4,458,608,OutlineColor,4,.6f);
        Box(-2,RoomTop-2,454,604,PanelColor,2);
    }
    Rect LobbyTile(int id){
        var r=LobbyRect(id);
        float radius=id==0?32:id==1||id==4?22:27;
        Box(r.x,r.y+5,r.width,r.height,OutlineColor,radius);
        if(pressed==id&&r.Contains(pointer))r.y+=4;
        Box(r.x,r.y,r.width,r.height,PanelColor,radius);
        if(id==0)Box(r.x+4,r.y+4,r.width-8,r.height-8,ActionColor,radius-4);
        return r;
    }
    void DrawInfoToggle(Rect r){
        float x=r.center.x,y=r.center.y;
        Box(x-19,y-16,38,38,OutlineColor,19);
        if(pressed==11&&r.Contains(pointer))y+=3;
        Box(x-19,y-19,38,38,PanelColor,19);
        Box(x-15,y-11,30,22,showHamInfo?ActionColor:SoftColor,6);
        Pic(0,x-6,y,8);
        for(int i=-1;i<=1;i++)
            Box(x+3,y+i*4-1,i==1?5:8,2,showHamInfo?ActionInk:InkColor,1);
        if(!showHamInfo){
            var old=GUI.matrix;
            GUI.matrix=old*Matrix4x4.TRS(new Vector3(x,y),Quaternion.Euler(0,0,-45),Vector3.one);
            Box(-18,-3,36,6,PanelColor,3);
            Box(-18,-1.7f,36,3.4f,0xd74b52,2);
            GUI.matrix=old;
        }
    }
    void DrawLobby(){
        EnsureVillage();
        room=village;
        try{DrawRoom(true);}finally{room=null;}
        if(Time.unscaledTime<cookieNotice)CookieToast();
        if(village.held!=null||alienHeld)return;
        var r=LobbyTile(2);
        Pic(profile.icon,43,r.y+27,23);
        Label(70,r.y+3,110,26,profile.nick,17,InkColor);
        Label(70,r.y+28,110,21,THamProfile,12,AccentColor);
#if UNITY_EDITOR || UNITY_IOS
        r=LobbyTile(7);
        Pic(Bowl.Seed,225,r.y+27,15,-24);
        Label(244,r.y,77,54,seedWallet.balance.ToString("N0"),19,InkColor);
        Box(325,r.y+8,38,38,ActionColor,19);
        Label(325,r.y+6,38,38,"+",26,ActionInk);
#endif
        r=LobbyTile(3);
        GUI.DrawTexture(new Rect(r.center.x-20,r.center.y-20,40,40),lobbySettingsIcon);
        r=LobbyTile(6);
        GUI.DrawTexture(new Rect(r.center.x-18,r.center.y-18,36,36),lobbyCrownIcon);
        r=LobbyTile(5);
        GUI.DrawTexture(new Rect(r.center.x-16,r.center.y-16,32,32),lobbyHelpIcon);
        var nameRect=LobbyRect(8);
        float nameY=nameRect.y+3;
        DrawCookies(LobbyRect(9));
        DrawQuestIcon(LobbyTile(10));
        DrawInfoToggle(LobbyRect(11));
        Box(nameRect.x,nameY+3,nameRect.width,38,OutlineColor,19);
        Box(nameRect.x,nameY,nameRect.width,38,PanelColor,19);
        Label(nameRect.x+4,nameY,nameRect.width-(CurrentMap==Theme.Home?8:30),38,MapName(CurrentMap),15,InkColor);
        if(CurrentMap!=Theme.Home){
            Box(nameRect.xMax-25,nameY+8,22,22,SoftColor,11);
            Label(nameRect.xMax-25,nameY+7,22,22,"i",15,InkColor);
        }
        r=LobbyTile(0);
        Label(151,r.y,169,66,TPlay,29,ActionInk);
        for(int i=0;i<10;i++)Box(138+2*i,r.y+21+i*1.25f,3,26-i*2.5f,ActionInk,1);
        r=LobbyTile(1);
        GUI.DrawTexture(new Rect(r.center.x-24,r.y+5,48,36),lobbyMapIcon,ScaleMode.ScaleToFit);
        Label(19,r.y+39,66,25,TMaps,14,InkColor);
        r=LobbyTile(4);
        GUI.DrawTexture(new Rect(r.center.x-18,r.y+5,36,36),lobbyExitIcon);
        Label(365,r.y+39,66,25,TExit,14,InkColor);
        if(showHamInfo&&village.focus!=null&&Time.unscaledTime<infoUntil){
            var info=HamInfo(village.focus.id);
            Box(30,606,390,74,PanelColor,24,.96f);
            Label(40,608,370,32,info.name,19,AccentColor);
            Label(40,640,370,32,info.bio,15,InkColor);
        }
        if(page==Page.Home&&picnicGuide)DrawPicnicGuide();
        else if(page==Page.Home&&!ranks&&!questOpen&&!cookieHelp&&!giftPending&&alienPanel==AlienPanel.None)DrawLobbyTip();
    }
    Texture2D roomArt,roomWalk;
    // Keep the second toolbar above the scene, including its shadow, on short screens.
    float RoomTop=>Mathf.Max(86,120+RoomHeaderOffset);
    string RoomTitle=>L("햄찌의 하루","Hammy House","ハムの一日");
    void LoadRoomArt(){
        roomArt=Resources.Load<Texture2D>(RoomPath);
        if(Garden)LoadPicnicArt();
        if(Ocean&&!whale)whale=Resources.Load<Texture2D>("OceanWhale");
        if(room!=null){pressedPet=null;room.SetActivities(Garden,Camp,Ocean,SpaceMap);ResetPicnicGuide();}
    }
    void OpenRoom(){
        LoadRoomArt();
        if(!roomWalk)roomWalk=Resources.Load<Texture2D>("RoomWalk");
        room=new RoomLife(VisibleMask,System.Environment.TickCount);
        room.SetActivities(Garden,Camp,Ocean,SpaceMap);pressedPet=null;
        ResetPicnicGuide();
        Sound("Tap");
    }
    void RoomInput(){
        bool tap=Input.GetMouseButtonUp(0);
        if((Garden||Camp||Ocean||SpaceMap)&&PicnicGuideInput(tap))return;
        if(Input.GetKeyDown(KeyCode.Escape)||(tap&&!alienTouched&&room.held==null&&pressedPet==null&&new Rect(12,17+RoomHeaderOffset,100,54).Contains(pointer))){
            CancelAlienDrag();room=null;pressedPet=null;Sound("Tap");return;
        }
        bool watching=room.eventTime>0;
        if(StepAlienRoom())return;
        if(watching||room.eventTime>0){pressedPet=null;return;}
        if((Garden||Camp||Ocean||SpaceMap)&&PicnicInput(tap))return;
        if(tap&&QuestPetTap(pointer.x,pointer.y-RoomTop))
            Sound("Squeak",.28f,1.16f-.03f*room.focus.id);
    }
    void RoomHeart(float x,float y,float time){
        float size=Mathf.Clamp01(time*4)*Mathf.Clamp01((1.12f-time)*8);
        // The visitor loop includes a pause between hearts. Zero scale is not invertible.
        if(size<=0f)return;
        var old=GUI.matrix;
        GUI.matrix=old*Matrix4x4.TRS(new Vector3(x,y+time*23-24),Quaternion.identity,new Vector3(size,size,1));
        Box(-10,-8,12,12,0xf45368,6);Box(-2,-8,12,12,0xf45368,6);
        Box(-7,-6,3,3,white,1.5f);
        GUI.matrix*=Matrix4x4.Rotate(Quaternion.Euler(0,0,45));
        Box(-6,-6,12,12,0xf45368,1);
        GUI.matrix=old;
    }
    string RoomWords()=>CurrentMap switch {
        Theme.Garden=>GardenWords(),
        Theme.Camp=>CampWords(),
        Theme.Ocean=>OceanWords(),
        Theme.Space=>SpaceWords(),
        _=>HomeWords()
    };
    string GardenWords()=>room.line switch {
        RoomLife.Line.Swing=>L("그네 탄다, 슝!","Wheee!","ブランコだ！"),
        RoomLife.Line.Higher=>L("더 높이~!","Higher!","もっと高く！"),
        RoomLife.Line.Duck=>L("오리야 안녕!","Hi, duckies!","アヒルさん、やあ！"),
        RoomLife.Line.Catch=>L("잡았다, 찍!","Caught it!","つかまえた！"),
        RoomLife.Line.Dango=>room.speaker.id==4?L("한 입만 더!","One more bite!","もうひとくち！"):L("당고 먹자!","Dango time!","お団子食べよう！"),
        RoomLife.Line.Flower=>L("이 꽃은 네 거야!","A flower for you!","お花をどうぞ！"),
        RoomLife.Line.Shower=>L("우와, 벚꽃비다!","Petal shower!","わあ、花吹雪！"),
        RoomLife.Line.Squeak=>L("꽃비다, 찍!","Petal rain!","花吹雪だ！"),
        RoomLife.Line.Chirp=>L("팔랑팔랑~","Flutter by!","ひらひら〜"),
        RoomLife.Line.Hello=>L("꽃구경 왔어?","Here for blooms?","お花見に来た？"),
        RoomLife.Line.Tickles=>L("꽃잎인 줄 알았어!","Was that a petal?","花びらかと思った！"),
        RoomLife.Line.Again=>L("꽃잎 또 붙었어?","More petals?","また花びら？"),
        RoomLife.Line.Play=>L("꽃잎 잡기 하자!","Catch a petal!","花びらを追おう！"),
        RoomLife.Line.Friend=>L("꽃길 같이 걷자!","Walk with me!","桜並木を歩こう！"),
        RoomLife.Line.Share=>L("봄 소풍 간식이야!","Picnic treat!","お花見のおやつ！"),
        RoomLife.Line.Awake=>L("벌써 봄이야…?","Spring already?","もう春なの…？"),
        RoomLife.Line.Book=>L("꽃잎 책갈피다!","Petal bookmark!","花びらのしおり！"),
        RoomLife.Line.Snack=>L("벚꽃 맛이 나!","Tastes like spring!","桜の味がする！"),
        _=>room.speaker.id switch {
            0=>L("나도 꽃 필까?","Will I bloom too?","ぼくも咲くかな？"),
            1=>L("귀에 꽃잎이 쏙!","Petal in my ear!","耳に花びらが！"),
            2=>L("꽃잎 세례다!","Petal attack!","花びら攻撃！"),
            3=>L("내 볼도 벚꽃색…","Rosy cheeks…","ほっぺも桜色…"),
            4=>L("꽃놀이엔 간식이지!","Picnic time!","花よりおやつ！"),
            5=>L("봄볕에 노곤해…","Sleepy sunshine…","春の日差しで眠い…"),
            6=>L("꽃잎은 다섯 장!","Five petals!","花びらは５枚！"),
            7=>L("벚꽃 리본 어때?","Like my flower bow?","桜のリボンどう？"),
            8=>L("털에 꽃이 폈어!","Blooms in my fur!","毛に花が咲いた！"),
            9=>L("꽃바람 타고 슝!","Breezing by!","春風に乗って！"),
            _=>L("벚꽃 왕관이로다!","A blossom crown!","桜の王冠じゃ！")
        }
    };
    string CampWords()=>room.line switch {
        RoomLife.Line.Roast=>L("노릇노릇~","Toasty!","こんがり〜"),
        RoomLife.Line.Burn=>L("내 마시멜로…","My marshmallow…","マシュマロが…"),
        RoomLife.Line.Tent=>L("잘 자요…","Night night…","おやすみ…"),
        RoomLife.Line.Log=>L("다리 흔들흔들~","Swing, swing!","ぶらぶら〜"),
        RoomLife.Line.Nut=>L("도토리다!","An acorn!","どんぐりだ！"),
        RoomLife.Line.Glow=>L("반짝이 잡자!","Catch the light!","ホタルだ！"),
        RoomLife.Line.Lantern=>room.lightsOff?L("깜깜해!","So dark!","真っ暗！"):L("아, 눈부셔!","So bright!","まぶしい！"),
        RoomLife.Line.Wish=>room.wish switch {
            0=>L("우와아아!","Wowwww!","わああ！"),
            1=>L("소원 빌어야지!","Make a wish!","お願いしよう！"),
            2=>L("씨앗 무한 리필!","Endless seeds!","種をいっぱい！"),
            3=>L("내일도 같이 놀자!","Play tomorrow?","明日も遊ぼう！"),
            4=>L("별 하나 갖고 싶다…","A star for me…","星がほしいな…"),
            _=>L("나도 날아갈래!","Let me fly!","ぼくも飛びたい！")
        },
        RoomLife.Line.Squeak=>L("별똥별이다, 찍!","Shooting star!","流れ星だ！"),
        RoomLife.Line.Chirp=>L("타닥타닥~","Crackle, pop!","ぱちぱち〜"),
        RoomLife.Line.Hello=>L("불 쬐러 왔어?","Come warm up!","火にあたる？"),
        RoomLife.Line.Tickles=>L("반딧불이인 줄!","A firefly?!","ホタルかと思った！"),
        RoomLife.Line.Again=>L("소원 하나 더!","One more wish!","もう一つお願い！"),
        RoomLife.Line.Play=>L("별 세기 하자!","Count the stars!","星を数えよう！"),
        RoomLife.Line.Friend=>L("내 옆에 앉아!","Sit by me!","となりに座って！"),
        RoomLife.Line.Share=>L("갓 구운 씨앗이야!","Toasted seeds!","焼きたての種だよ！"),
        RoomLife.Line.Awake=>L("별 보다가 잤네…","Dozed off…","星を見てたら寝た…"),
        RoomLife.Line.Book=>L("별자리 찾았다!","Found the Dipper!","星座を見つけた！"),
        RoomLife.Line.Snack=>L("노릇노릇 고소해!","Nice and toasty!","こんがり焼けた！"),
        _=>room.speaker.id switch {
            0=>L("별빛에도 자랄까?","Can stars grow me?","星の光で育つかな？"),
            1=>L("풀벌레 소리다!","Hear the crickets?","虫の声がする！"),
            2=>L("귀신 얘기 해줄까?","Ghost story?","怖い話、聞く？"),
            3=>L("불빛에 볼이 발그레","Campfire blush…","焚き火で赤い顔…"),
            4=>L("마시멜로 어디 갔지?","Where's my s'more?","マシュマロはどこ？"),
            5=>L("침낭이 포근해…","Cozy sleeping bag…","寝袋ぬくぬく…"),
            6=>L("저게 북극성이야!","The North Star!","あれが北極星！"),
            7=>L("별빛 리본 반짝!","My bow sparkles!","星色のリボン！"),
            8=>L("추우면 나한테 와!","Need a cuddle?","寒いならおいで！"),
            9=>L("달까지 날아볼까?","Fly to the moon?","月まで飛ぼうか？"),
            _=>L("분위기가 좋구만!","What a fine night!","いい雰囲気じゃ！")
        }
    };
    string OceanWords()=>room.line switch {
        RoomLife.Line.Crown=>L("내가 바다의 왕!","I rule the sea!","海の王様だ！"),
        RoomLife.Line.Shell=>L("파도가 자장가네…","Wave lullaby…","波の子守歌…"),
        RoomLife.Line.Float=>L("동글동글 둥실!","Up I go!","ぷかぷか！"),
        RoomLife.Line.Fish=>L("물꼬기, 친구하자!","Fishy, be my pal!","お魚さん、遊ぼ！"),
        RoomLife.Line.Dance=>L("살랑살랑~","Sway with me!","ゆらゆら〜"),
        RoomLife.Line.Pearl=>L("너한테 줄게!","A pearl for you!","真珠をあげる！"),
        RoomLife.Line.Whale=>room.wish switch {
            0=>L("빛고래다!","A glow whale!","光るクジラだ！"),
            1=>L("등에 별이 있어!","A starry back!","背中に星が！"),
            2=>L("나도 태워 줘!","Take me along!","乗せて〜！"),
            3=>L("바다가 반짝여!","Sparkly sea!","海がキラキラ！"),
            4=>L("안녕, 고래야!","Hello, whale!","クジラさん！"),
            _=>L("또 만나자!","See you soon!","また会おうね！")
        },
        RoomLife.Line.Squeak=>L("뽀글뽀글, 찍!","Bubble, squeak!","ぷくぷく、ちゅ！"),
        RoomLife.Line.Chirp=>L("둥실둥실~","Floaty, floaty!","ぷかぷか〜"),
        RoomLife.Line.Hello=>L("같이 헤엄칠래?","Swim with me?","一緒に泳ぐ？"),
        RoomLife.Line.Tickles=>L("물방울 간지러워!","Bubbles tickle!","泡がくすぐったい！"),
        RoomLife.Line.Again=>L("한 번 더 풍덩!","Splash again!","もう一度ざぶん！"),
        RoomLife.Line.Play=>L("산호 뒤에 숨어!","Hide in the reef!","サンゴに隠れて！"),
        RoomLife.Line.Friend=>L("해파리 보러 가자!","Let's see jellies!","クラゲを見に行こう！"),
        RoomLife.Line.Share=>L("조개에 담아 줄게!","A shell of seeds!","貝殻に入れてあげる！"),
        RoomLife.Line.Awake=>L("파도에 흔들흔들…","Rocked by waves…","波にゆらゆら…"),
        RoomLife.Line.Book=>L("물고기 도감이야!","A fish guide!","お魚図鑑だよ！"),
        RoomLife.Line.Snack=>L("짭짤한 씨앗이네!","Salty seeds!","しょっぱい種だ！"),
        _=>room.speaker.id switch {
            0=>L("물꼬기, 친구하자!","Fishy, be my pal!","お魚さん、遊ぼ！"),
            1=>L("조개에서 파도 소리!","I hear the waves!","貝から波の音！"),
            2=>L("복어 흉내다, 뿡!","Pufferfish face!","フグのまね、ぷう！"),
            3=>L("산호 뒤에 숨을래…","Behind the coral…","サンゴに隠れよう…"),
            4=>L("미역도 간식이야?","Seaweed snack?","ワカメもおやつ？"),
            5=>L("조개 침대 좋다…","A seashell bed…","貝のベッドだ…"),
            6=>L("불가사리도 별일까?","A starfish… a star?","ヒトデも星かな？"),
            7=>L("진주 리본 어때?","Like my pearl bow?","真珠のリボンどう？"),
            8=>L("내 털이 둥둥 떠!","My fluff floats!","毛がふわふわ浮く！"),
            9=>L("해파리랑 춤출래!","Jellyfish dance!","クラゲと踊るよ！"),
            _=>L("여기가 용궁인가!","My sea palace!","ここは竜宮城か！")
        }
    };
    string HomeWords()=>room.line switch {
        RoomLife.Line.Squeak=>L("찍찍!","Squeak!","ちゅっちゅ！"),
        RoomLife.Line.Chirp=>L("뽀짝뽀짝~","Pitter-pat!","とことこ♪"),
        RoomLife.Line.Hello=>L("집사님, 안녕!","Hi, "+profile.nick+"!",profile.nick+"さん、やっほー！"),
        RoomLife.Line.Tickles=>L("간지러워!","That tickles!","くすぐったい！"),
        RoomLife.Line.Again=>L("한 번 더!","Again!","もう一回！"),
        RoomLife.Line.Play=>L(profile.nick+" 집사님, 놀아요!","Let's play, "+profile.nick+"!",profile.nick+"さん、遊ぼう！"),
        RoomLife.Line.Friend=>L("반가워, 찍!","Hi, buddy!","会えたね！"),
        RoomLife.Line.Share=>L("하나 줄게!","For you!","どうぞ！"),
        RoomLife.Line.Awake=>L("으응… 아침이야?","Morning…?","もう朝…？"),
        RoomLife.Line.Book=>L("다음 장은…","Next page…","次のページは…"),
        RoomLife.Line.Snack=>L("오물오물","Nom nom!","もぐもぐ"),
        _=>room.speaker.id switch {
            0=>L("쑥쑥 자랄래!","Grow, sprout!","大きくなあれ！"),
            1=>L("무슨 소리지?","What's that?","何の音？"),
            2=>L("메롱~","Gotcha!","べーっ！"),
            3=>L("헤헤… 부끄러워","I'm shy…","照れちゃう…"),
            4=>L("씨앗 더 없어?","More seeds?","種、ある？"),
            5=>L("딱 5분만…","Five more…","あと5分…"),
            6=>L("아하, 그렇구나!","Aha! I see!","なるほど！"),
            7=>L("리본 어때?","Like my bow?","リボンどう？"),
            8=>L("폭신폭신해~","So fluffy!","ふわふわ〜"),
            9=>L("구름 타러 갈까?","Cloud ride?","雲に乗る？"),
            _=>L("짐은 배고프다!","A royal snack!","王様は腹ぺこ！")
        }
    };
    void DrawSpeech(){
        var p=room.speaker;
        if(p==null)return;
        string words=RoomWords();
        if(p.id==6&&(room.line==RoomLife.Line.Personal||room.line==RoomLife.Line.Again||room.line==RoomLife.Line.Book)){
            words=p.signatureLine switch {
                2=>L("앗, 내 안경!","My glasses!","あっ、メガネ！"),
                3=>L("아, 쓰고 있네…","Oh, they're on!","かけてた…"),
                4=>L("씨앗 찾는 기계야!","Seed detector!","タネ探しマシン！"),
                5=>L("어라? 거꾸로네!","Oops, upside down!","あれ？逆さまだ！"),
                _=>words
            };
        }
        if(room.line==RoomLife.Line.Personal||room.line==RoomLife.Line.Again){
            words=(p.id,p.signatureLine) switch {
                (7,2)=>L("하나, 둘, 찰칵!","One, two, snap!","はい、チーズ！"),
                (7,3)=>L("앗, 눈 감았어!","Oops, I blinked!","あっ、目つぶった！"),
                (7,4)=>L("리본 똑바로 됐어?","Bow on straight?","リボン曲がってる？"),
                (7,5)=>L("우리 같이 찍자!","Selfie together?","一緒に撮ろう！"),
                (8,2)=>L("내 모자도 졸려…","Sleepy hat…","帽子もねむねむ…"),
                (8,3)=>L("꼬옥 안아 줄까?","Want a big hug?","ぎゅってする？"),
                (8,4)=>L("하프 소리 들려?","Hear that harp?","ハープが聞こえる？"),
                (8,5)=>L("구름도 졸린가 봐…","Sleepy cloud…","雲も眠そう…"),
                (9,2)=>L("딩동♪ 꿈 배달이요!","Dream delivery!","夢をお届け！"),
                (9,3)=>L("한 곡 더 들을래?","One more song?","もう一曲どう？"),
                (9,4)=>L("구름 옆에 누워 봐","Rest by the cloud","雲のそばでごろん"),
                (9,5)=>L("별빛을 조율 중이야","Tuning the stars","星を調律中だよ"),
                _=>words
            };
        }
        float w=Mathf.Clamp(24+words.Length*(EN?9:16),72,184);
        var box=room.Bubble(w);
        float x=box.x,y=RoomTop+box.y;
        var old=GUI.color;
        GUI.color=new Color(1,1,1,Mathf.Clamp01(Mathf.Min(room.speechTime,2.1f-room.speechTime)*7));
        Box(x-2,y-2,w+4,39,OutlineColor,19);
        Box(x,y,w,34,PanelColor,17);
        float tail=Mathf.Clamp(p.x,x+14,x+w-14);
        float bottom=box.y>p.y-p.lift?y:y+34;
        float sign=bottom==y?-1:1;
        for(int i=0;i<2;i++){
            float tx=Mathf.Lerp(tail,p.x,.16f+i*.23f);
            float ty=bottom+sign*(5+i*8);
            float r=5-i*2;
            Box(tx-r-1,ty-r-1,r*2+2,r*2+2,OutlineColor,r+1);
            Box(tx-r,ty-r,r*2,r*2,PanelColor,r);
        }
        Label(x+7,y,w-14,34,words,15,InkColor);
        GUI.color=old;
    }
    float RoomHeaderOffset=>-.65f*extraY;
    void DrawRoom(bool lobbyView=false){
        var bounds=FullScreenRect;
        var layout=GUI.matrix;
        if(lobbyView)DrawRoomEdges(bounds);
        else{
        Box(bounds.x,bounds.y,bounds.width,bounds.height,PanelColor);
        GUI.matrix=layout*Matrix4x4.Translate(Vector3.up*RoomHeaderOffset);
        Chip(12,17,100,54,TBack);
        Label(114,12,222,62,RoomTitle,27,Camp?AccentColor:InkColor);
        Box(350,24,85,40,CardColor,18);
        Label(350,24,85,40,room.pets.Count+" / "+(Bowl.MaxLevel+1),17,InkColor);
        if(Garden||Camp||Ocean||SpaceMap)Chip(302,22,42,42,"?");
        GUI.matrix=layout;
        }
        GUI.DrawTexture(new Rect(0,RoomTop,450,600),roomArt);
        if(SpaceMap){SpaceStars(RoomTop);DrawRocket();if(room.eventTime>0)SpaceVisit();}
        else if(Ocean){OceanLife(false,true);if(room.eventTime>0)WhaleVisit();}
        else if(Camp){NightLights(false,true);DrawCampSite();}
        else if(Garden){Petals(false,true);DrawPicnic();}
        if(PhotoScene&&groupPhoto){DrawPhotoGroup();return;}
        if(royal!=Royal.None){DrawRoyal();return;}
        if(dreaming){DrawDream();return;}
        foreach(var pet in room.pets){
            if(pet==room.held||pet==room.rider)continue;
            float r=pet.radius;
            Box(pet.x-r*.85f,RoomTop+pet.y+r*.66f,r*1.7f,10,Camp?0x11162du:Garden?0x9e4961u:0x864228u,5,Camp?.36f:.17f);
        }
        foreach(var pet in room.pets){
            if(pet==room.held)continue;
            if(SpaceMap&&DrawSpacePose(pet))continue;
            if(Ocean&&DrawSeaPose(pet))continue;
            if(Camp&&DrawCampPose(pet))continue;
            float y=RoomTop+pet.y-pet.lift;
            var face=pet.smile>0?Bowl.Ball.Face.Happy:pet.body.Eyes;
            float tilt=pet==room.rider?room.swingAngle:pet.walking*5*Mathf.Sin(pet.phase*7);
            if(pet.facing==RoomLife.Facing.Front||!roomWalk)
                Pic(pet.id,pet.x,y,pet.radius,tilt,face,0,pet.body,true);
            else{
                int column=pet.frame+(pet.facing==RoomLife.Facing.Back?4:0);
                bool leftward=pet.facing==RoomLife.Facing.Left;
                float r=pet.radius*1.1f;
                // 160px tiles with an 8px gutter. Mirror the right-facing walk for left.
                var uv=new Rect((column*160+(leftward?152:8))/1280f,
                    ((10-pet.id)*160+8)/1760f,(leftward?-144:144)/1280f,144/1760f);
                GUI.DrawTextureWithTexCoords(new Rect(pet.x-r,y-r,2*r,2*r),roomWalk,uv);
            }
            if(Garden)DrawPicnicPet(pet,y);
            if(Camp)CampProps(pet,y);
        }
        if(room.gift>0&&room.eventTime<=0){
            var a=room.giver;var b=room.receiver;
            float t=1-room.gift;
            float gx=Mathf.Lerp(a.x,b.x,t),gy=RoomTop+Mathf.Lerp(a.y,b.y,t)-42*Mathf.Sin(t*Mathf.PI);
            if(Garden)GUI.DrawTexture(new Rect(gx-14,gy-14,28,28),picnicFlower);
            else if(SpaceMap)Glint(gx,gy,15);
            else if(Ocean)Pearl(gx,gy,10);
            else if(Camp)Marshmallow(gx,gy,0xffefd4);
            else Pic(Bowl.Seed,gx,gy,10,180*t);
        }
        if(PhotoScene){
            if(HasAlien&&!(SpaceMap&&room.eventTime>0))AlienArt(alienPos.x,RoomTop+alienPos.y,25,false);
            return;
        }
        foreach(var pet in room.pets)if(room.eventTime<=0&&pet!=room.held&&pet.heart>0)
            RoomHeart(pet.x+(pet==room.speaker?pet.radius:0),RoomTop+pet.y-pet.lift-pet.radius-12,pet.heart);
        if(Camp&&room.eventTime<=0)DrawFireflies();
        if(SpaceMap&&room.eventTime>0&&HasAlien)DrawSkyGuests();
        else if(room.held==null&&!AlienTalking&&!alienHeld)DrawSpeech();
        if(HasAlien&&!(SpaceMap&&room.eventTime>0))DrawAlienFriend();
        if(lobbyView){
            if(room.held!=null){
                Box(14,699,422,86,CardColor,22);
                DrawHeldPet();
            }
            return;
        }
        GUI.matrix=layout*Matrix4x4.Translate(Vector3.up*(.65f*extraY));
        Box(14,699,422,86,CardColor,22);
        if(room.held!=null){GUI.matrix=layout;DrawHeldPet();return;}
        if(!showHamInfo||room.focus==null){
            Label(24,702,402,42,L("햄찌를 톡 눌러 인사해 봐요!","Tap a hamster to say hello!","ハムちゃんをタップしてごあいさつ！"),19,AccentColor);
            Label(24,742,402,32,SpaceMap?L("행성이나 로켓을 눌러 우주를 탐험해요","Tap a planet or the rocket to explore.","惑星やロケットをタップして冒険しよう"):Ocean?L("조개로 옮기거나 해파리와 산호를 눌러 봐요","Try a shell, or tap a jellyfish or coral.","貝に運んだり、クラゲやサンゴをタップ！"):Camp?L("길게 눌러 옮기거나 랜턴과 반딧불이를 눌러 봐요","Hold and drag, or tap the lantern and fireflies.","長押しで移動。ランタンやホタルをタップ！"):Garden?L("길게 눌러 옮기거나 벚나무와 오리를 눌러 봐요","Hold and drag, or tap the trees and ducks.","長押しで移動。桜やアヒルもタップしてね"):L("새로 만난 햄찌도 여기에 살아요","New hamsters move in as you unlock them.","仲間が増えるとここに引っ越してくるよ"),15,InkColor);
        }else{
            int id=room.focus.id;
            var info=HamInfo(id);
            Pic(id,59,742,31);
            Label(98,705,324,36,info.name,19,AccentColor);
            Label(98,741,324,34,info.bio,15,InkColor);
        }
        GUI.matrix=layout;
        if((Garden||Camp||Ocean||SpaceMap)&&picnicGuide)DrawPicnicGuide();
    }
}
