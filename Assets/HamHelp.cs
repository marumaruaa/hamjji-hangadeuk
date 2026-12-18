using UnityEngine;

public partial class HamGame {
    int helpTab;
    const string FeedbackEmail="whwjdgns1130@gmail.com";
    Rect HelpControl(int i)=>i switch {
        4=>new Rect(31,688,130,58),
        5=>new Rect(169,688,250,58),
        _=>new Rect(30+i*99,125,93,52)
    };
    bool feedbackOpen;
    float copiedUntil;
    static readonly Rect FeedbackLink=new Rect(54,392,342,62);
    static readonly Rect FeedbackCopy=new Rect(54,480,165,54);
    static readonly Rect FeedbackClose=new Rect(231,480,165,54);
    void ComposeFeedback(){
        string subject=L("햄찌가 한가득 피드백","Hamster Game Feedback","ハムちゃんゲームへのご意見");
        Application.OpenURL("mailto:"+FeedbackEmail+"?subject="+System.Uri.EscapeDataString(subject));
    }
    void HelpInput(){
        if(feedbackOpen){
            if(Input.GetKeyDown(KeyCode.Escape)){feedbackOpen=false;pressed=-1;return;}
            int action=FeedbackLink.Contains(pointer)?0:FeedbackCopy.Contains(pointer)?1:FeedbackClose.Contains(pointer)?2:-1;
            if(Input.GetMouseButtonDown(0))pressed=action;
            if(!Input.GetMouseButtonUp(0))return;
            bool activate=action>=0&&action==pressed;
            pressed=-1;
            if(!activate)return;
            Sound("Tap",.34f);
            if(action==0)ComposeFeedback();
            else if(action==1){
                GUIUtility.systemCopyBuffer=FeedbackEmail;
                copiedUntil=Time.unscaledTime+2;
            }else feedbackOpen=false;
            return;
        }
        if(Input.GetKeyDown(KeyCode.Escape)){pressed=-1;page=Page.Home;return;}
        int hit=-1;
        for(int i=0;i<6;i++)if(HelpControl(i).Contains(pointer))hit=i;
        if(Input.GetMouseButtonDown(0))pressed=hit;
        if(!Input.GetMouseButtonUp(0))return;
        int choice=pressed;pressed=-1;
        if(choice<0||choice!=hit)return;
        Sound("Tap",.34f);
        if(choice==4){page=Page.Home;return;}
        if(choice==5){feedbackOpen=true;copiedUntil=0;return;}
        helpTab=choice;
        if(helpTab==2)LoadRoomArt();
    }
    void DrawHelp(){
        Box(14,39,422,728,OutlineColor,34);
        Box(17,42,416,722,PanelColor,31);
        Label(40,54,370,57,L("햄찌 도움말","Hamster Guide","ハムちゃんガイド"),28,InkColor);
        for(int i=0;i<6;i++){
            var r=HelpControl(i);
            string caption=i==0?L("게임 방법","How to play","遊び方"):
                i==1?L("맵 해금","Maps","マップ解放"):i==2?RoomTitle:i==3?CookieTitle:i==4?TBack:
                L("개발자에게 메일 보내기","Email the developer","開発者にメールを送る");
            Chip(r.x,r.y,r.width,r.height,caption,i==helpTab||i==5);
        }
        if(helpTab==0)PlayGuide();
        else if(helpTab==1)MapGuide();
        else if(helpTab==2)RoomGuide();
        else CookieGuide();
        if(feedbackOpen)DrawFeedback();
    }
    void CookieGuide(){
        CookieIcon(94,227,25);
        Label(136,186,240,28,CookieTitle+"   "+cookies.ToString("N0"),21,InkColor);
        Label(136,211,240,22,L("오늘의 부탁 · 하루 최대 150개","Daily quests · Up to 150","今日のお願い · 1日最大150枚"),14,AccentColor);
        Label(136,234,240,22,L("출석 30개 · 7일차 100개","Check-in 30 · Day 7: 100","出席30枚・7日目100枚"),14,AccentColor);
        void Reward(int y,string text,int amount){
            Box(31,y,388,44,CardColor,16);
            Label(41,y,267,44,text,16,InkColor);
            CookieIcon(329,y+22,14);
            Label(348,y,63,44,"+"+amount,16,AccentColor);
        }
        Reward(260,L("첫 접속 선물","Welcome gift","初回プレゼント"),WelcomeCookies);
        Reward(311,L("게임 종료 시 100점마다","Per 100 points at game over","ゲーム終了時に100点ごと"),1);
        Reward(362,L("새 햄찌를 처음 해금할 때","Each newly unlocked hamster","新しいハムを解放したとき"),30);
        Reward(413,L("맵별 히든 이벤트 첫 발견","First hidden event per map","各マップの隠しイベント初発見"),50);
        Reward(464,L("우주 택배 · 하루 한 번","Space parcel · Once daily","宇宙便 · 1日1回"),ParcelReward);
        Box(31,517,388,144,CardColor,20);
        Label(43,525,364,34,L("햄찌 이름 바꾸기","Rename a hamster","ハムの名前を変更"),19,AccentColor);
        Label(43,561,364,28,L("내 햄찌에서 친구를 골라 이름 변경을 눌러요.","Pick a hamster in your profile and tap Rename.","プロフィールでハムを選んで名前変更をタップ。"),15,InkColor);
        Label(43,589,364,28,L("햄찌마다 처음은 무료, 그다음부터 100쿠키예요.","First rename per hamster is free, then 100 cookies.","各ハムの初回は無料、次から100クッキー。"),15,InkColor);
        Label(43,617,364,28,L("기본 이름으로 돌아가는 건 언제나 무료예요.","Restoring the original name is always free.","元の名前に戻すのはいつでも無料だよ。"),15,InkColor);
    }
    void DrawFeedback(){
        Box(-600,-600,1800,2000,0x24162f,0,.56f);
        Box(28,235,394,330,OutlineColor,30);
        Box(33,240,384,320,PanelColor,26);
        Pic(0,225,232,39,0,Bowl.Ball.Face.Happy);
        Label(46,280,358,42,L("개발자에게 피드백을 보내 주세요!","Share your feedback!","ご意見をお聞かせください！"),21,AccentColor);
        Label(45,324,360,29,L("좋았던 점이나 불편했던 점을 들려주세요.","What did you enjoy? What could be better?","楽しかった点や気になった点を教えてね。"),15,InkColor);
        Label(45,353,360,29,L("아래 주소를 누르면 메일 앱이 열려요.","Tap the address to open your mail app.","下のアドレスを押すとメールアプリが開きます。"),15,InkColor);
        void ButtonAt(Rect r,string title,bool active=false)=>Chip(r.x,r.y,r.width,r.height,title,active);
        ButtonAt(FeedbackLink,FeedbackEmail,true);
        ButtonAt(FeedbackCopy,Time.unscaledTime<copiedUntil?L("복사했어요!","Copied!","コピーしました！"):L("주소 복사","Copy address","アドレスをコピー"));
        ButtonAt(FeedbackClose,L("닫기","Close","閉じる"));
    }
    void GuideRow(int y,string title,string line1,string line2){
        Box(31,y,388,107,CardColor,19);
        Label(143,y+8,265,33,title,19,AccentColor);
        Label(143,y+43,265,26,line1,15,InkColor);
        Label(143,y+69,265,26,line2,15,InkColor);
    }
    void PlayGuide(){
        GuideRow(195,L("원하는 곳에 톡!","Aim and drop","ねらって落とそう"),
            L("손가락을 좌우로 움직이고","Drag left or right.","指を左右に動かして"),
            L("손을 떼면 햄찌가 떨어져요.","Lift to drop your hamster.","指を離すと落ちるよ。"));
        Pic(0,86,235,23);
        for(int i=0;i<3;i++)Box(84,264+i*9,4,5,AccentColor,2);
        GuideRow(314,L("같은 단계끼리 합체","Match the same level","同じレベルで合体"),
            L("같은 햄찌 둘이 만나면","When two match, they grow","同じハムちゃんが出会うと"),
            L("한 단계 커지고 점수를 얻어요.","one level and earn points.","１段階成長して得点！"));
        Pic(0,61,347,17);Pic(0,111,347,17);
        Label(76,332,20,30,"+",16,InkColor);Pic(1,86,390,23);
        GuideRow(433,L("해바라기씨는 간식!","Sunflower snack","ひまわりの種"),
            L("가끔 나오는 씨앗을 먹으면","A rare seed helps a hamster","たまに出る種を食べると"),
            L("혼자서도 한 단계 커져요.","grow without a match.","ひとりでも１段階成長！"));
        Pic(Bowl.Seed,58,470,14);Pic(4,98,496,30,0,Bowl.Ball.Face.Happy);
        GuideRow(552,L("점선을 조심해요","Watch the line","点線に注意"),
            L("점선 위로 쌓인 채 빨간 막대가","If the pile stays above the line","点線を越えたまま赤いゲージが"),
            L("가득 차면 게임이 끝나요.","until the bar fills, game over!","いっぱいになるとゲーム終了。"));
        Pic(3,85,592,20);Pic(0,64,628,17);Pic(1,107,624,20);
        for(int j=0;j<6;j++)Box(42+j*16,585,10,4,berry,2);
    }
    void MapGuide(){
        Label(36,194,378,36,L("한 판의 최고 기록으로 열려요","Unlock with your best single game","１回の最高スコアで解放"),20,InkColor);
        Label(40,232,370,32,TBest+"   "+ScoreText(best.ToString("N0")),17,AccentColor);
        for(int i=0;i<MapCount;i++){
            Theme map=(Theme)i;
            int goal=Goal(map),y=266+68*i;
            Box(31,y,388,64,CardColor,18);
            if(i==0)Pic(0,88,y+32,26);
            else GUI.DrawTextureWithTexCoords(new Rect(44,y+6,88,52),map==Theme.Space?spaceSky:map==Theme.Ocean?oceanSky:map==Theme.Garden?gardenSky:campSky,map==Theme.Space?new Rect(.55f,.67f,.45f,.29f):new Rect(0,.11f,.69f,.274f));
            Label(142,y,264,28,MapName(map),19,InkColor);
            string status=goal==0?L("기본 제공","Available from the start","最初から遊べます"):
                ScoreText(goal.ToString("N0"))+" · "+(MapUnlocked(map)?L("해금 완료","Unlocked","解放済み"):TLocked);
            Label(142,y+26,264,23,status,15,AccentColor);
            if(goal>0){
                Box(164,y+52,220,6,SoftColor,3);
                if(best>0)Box(164,y+52,220*Mathf.Clamp01((float)best/goal),6,ActionColor,3);
            }
        }
        Label(35,609,380,28,L("시작 메뉴의 ‘맵 선택’에서 미리 보고","Preview maps in Choose map on the menu.","メニューの「マップ選択」で確認して"),16,InkColor);
        Label(35,637,380,28,L("‘적용하기’를 누르면 배경과 음악이 바뀌어요.","Tap Apply to change the scenery and music.","「決定」で背景と音楽が変わるよ。"),16,InkColor);
    }
    void RoomGuide(){
        Label(36,192,378,42,L("메인 화면에서 햄찌와 놀아요","Play with hammies on the home screen","ホーム画面でハムちゃんと遊ぼう"),17,AccentColor);
        GUI.DrawTextureWithTexCoords(new Rect(40,244,370,165),roomArt,new Rect(0,.42f,1,.335f));
        Pic(5,101,358,31,0,Bowl.Ball.Face.Blink);
        Pic(0,217,365,29,0,Bowl.Ball.Face.Happy);Pic(1,309,356,35);
        Box(167,269,100,44,PanelColor,20);
        Label(167,269,100,44,L("찍찍!","Squeak!","ちゅっ！"),17,InkColor);
        GuideRow(433,L("새 친구가 이사 와요","Meet new friends","仲間が増えるよ"),
            L("게임에서 처음 만든 햄찌가","Each new hamster you make","ゲームで初めて作った子が"),
            L("한 마리씩 방에 들어와요.","moves into your room.","お部屋にやってくるよ。"));
        Pic(2,86,487,36);
        if(Garden)GuideRow(552,L("벚꽃 소풍 즐기기","Spring picnic","お花見を楽しもう"),
            L("길게 눌러 그네나 돗자리로 옮겨요.","Hold and drag to the swing or mat.","長押しでブランコやシートへ。"),
            L("오리와 벚나무도 눌러 보세요!","Tap the ducks or cherry trees!","アヒルや桜もタップしてね！"));
        else if(SpaceMap)GuideRow(552,L("은하수 놀이터","Galaxy Playground","銀河の遊び場"),
            L("행성 위에 햄찌를 올려 봐요.","Drag a hamster to a planet.","惑星にハムちゃんを乗せよう。"),
            L("로켓을 누르면 우주로 출발!","Tap the rocket for liftoff!","ロケットをタップして出発！"));
        else if(Ocean)GuideRow(552,L("바닷속 나들이","Under the sea","海のお散歩"),
            L("큰 조개에 햄찌를 옮겨 봐요.","Drag to the big shell.","大きな貝に運んでみよう。"),
            L("산호를 눌러 물방울도 타요!","Tap coral for a bubble ride!","サンゴをタップして泡に乗ろう！"));
        else if(Camp)GuideRow(552,L("별빛 캠핑장","Starlight camp","星空キャンプ"),
            L("길게 눌러 모닥불로 옮겨요.","Hold and drag to the campfire.","長押しでたき火へ移動。"),
            L("별똥별이 뜨면 소원을 빌어요!","Wish on a shooting star!","流れ星にお願いしよう！"));
        else GuideRow(552,L("햄찌를 톡 눌러 봐요","Tap to say hello","タップでごあいさつ"),
            L("이름과 성격을 알아보고","See their names and traits.","名前や性格をチェック！"),
            L("말풍선으로 인사도 받아요.","Watch for speech bubbles!","吹き出しにも注目してね。"));
        Pic(3,86,613,32);RoomHeart(111,592,.7f);
    }
}
