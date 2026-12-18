using UnityEngine;

public partial class HamGame {
    string PicnicGuideKey=>SpaceMap?"space.hideGuide":Ocean?"ocean.hideGuide":Camp?"camp.hideGuide":"garden.hidePicnicGuide";
    bool picnicGuide;
    void ResetPicnicGuide(){
        picnicGuide=(Garden||Camp||Ocean||SpaceMap)&&PlayerPrefs.GetInt(PicnicGuideKey)==0;
    }
    bool PicnicGuideInput(bool tap){
        if(!picnicGuide){
            if(!Input.GetMouseButtonDown(0)||room.held!=null||!new Rect(302,22+RoomHeaderOffset,42,42).Contains(pointer))return false;
            pressedPet=null;picnicGuide=true;Sound("Tap");return true;
        }
        bool toggle=tap&&new Rect(42,639,204,58).Contains(pointer);
        if(toggle||Input.GetKeyDown(KeyCode.Escape)||(tap&&new Rect(258,639,150,58).Contains(pointer))){
            if(toggle){PlayerPrefs.SetInt(PicnicGuideKey,PlayerPrefs.GetInt(PicnicGuideKey)==0?1:0);PlayerPrefs.Save();}
            picnicGuide=false;Sound("Tap");
        }
        return true;
    }
    void DrawPicnicGuide(){
        var bounds=FullScreenRect;
        Box(bounds.x,bounds.y,bounds.width,bounds.height,0x492034,0,.48f);
        Box(22,81,406,639,PanelColor,28);
        Label(50,96,350,52,SpaceMap||Ocean?MapName(CurrentMap):Camp?L("별빛 캠핑장","Starlight camp","星空キャンプ"):L("벚꽃 정원 나들이","Cherry blossom picnic","桜の庭で遊ぼう"),24,InkColor);
        if(Ocean){Pearl(58,122,11);Pearl(392,122,11);}else if(Camp||SpaceMap){Glint(58,122,12);Glint(392,122,12);}else{
        GUI.DrawTexture(new Rect(42,106,32,32),picnicFlower);
        GUI.DrawTexture(new Rect(376,106,32,32),picnicFlower);
        }
        void Row(int y,string title,string first,string second){
            Box(42,y,366,108,CardColor,18);
            Label(48,y+6,354,34,title,18,AccentColor);
            Label(48,y+40,354,28,first,15,InkColor);
            Label(48,y+68,354,28,second,15,InkColor);
        }
        if(SpaceMap){
            Row(157,L("행성 탐험","Planet hopping","惑星めぐり"),
                L("햄찌를 길게 눌러 고리 행성에 올려요.","Hold and drag to orbit the ringed planet.","長押しで輪のある惑星へ運ぼう。"),
                L("파란 행성에선 둥실둥실 낮잠을 자요.","The blue planet is perfect for a nap.","青い惑星ではふわふわお昼寝。"));
            Row(275,L("우주로 출발!","Liftoff!","宇宙へ出発！"),
                L("오른쪽 로켓을 눌러 날아올라요.","Tap the rocket on the right to blast off.","右のロケットをタップして発射！"),
                L("빈 곳을 누르면 무중력 점프!","Tap an empty spot for a zero-g hop.","空いた場所をタップして無重力ジャンプ！"));
            Row(393,L("별을 선물해요","A star for you","星のプレゼント"),
                L("햄찌를 친구에게 옮겨 보세요.","Drag a hamster onto a friend.","ハムちゃんを友だちの所へ運ぼう。"),
                L("반짝이는 별을 건네줘요.","Watch them share a twinkling star.","きらきら星を贈るよ。"));
            Row(511,L("히든 이벤트 · 외계 손님","Hidden event · Alien guest","隠しイベント・宇宙のお客さん"),
                L("가끔 하늘에 비행접시가 나타나요.","Sometimes a flying saucer visits.","ときどき空に円盤が現れるよ。"),
                L("손님에게 이름을 지어 주면 어디든 함께해요!","Name your guest to travel together!","名前をつけるとどこでも一緒だよ！"));
        }else if(Ocean){
            Row(157,L("조개 궁전","Shell palace","貝のお城"),
                L("길게 눌러 큰 조개로 옮기면 진주 왕관!","Hold and drag to the big shell for a crown.","長押しで大きな貝に運ぶと王冠が！"),
                L("작은 조개에서는 낮잠을 자요.","Small shells make cozy beds.","小さな貝ではお昼寝。"));
            Row(275,L("바다 친구들","Sea friends","海の仲間たち"),
                L("해파리를 누르면 함께 춤춰요.","Tap a jellyfish to dance together.","クラゲをタップしてダンス！"),
                L("물고기를 누르면 무리가 몰려와요.","Tap a fish to call the whole school.","魚をタップすると仲間が集まるよ。"));
            Row(393,L("물방울과 진주","Bubbles and pearls","泡と真珠"),
                L("산호를 누르면 물방울을 타고 둥실!","Tap coral for a bubble ride!","サンゴをタップして泡に乗ろう！"),
                L("친구에게 옮기면 진주를 선물해요.","Drag to a friend to give a pearl.","友だちに重ねると真珠を贈るよ。"));
            Row(511,L("히든 이벤트 · 빛고래","Hidden event · Glow whale","隠しイベント・光るクジラ"),
                L("바다가 깊은 파란빛으로 물들면","When the sea turns deep blue,","海が深い青に染まったら"),
                L("머리 위로 빛나는 고래가 지나가요!","a glowing whale swims overhead!","光るクジラが頭の上を泳ぐよ！"));
        }else if(Camp){
            Row(157,L("모닥불 간식","By the fire","たき火のおやつ"),
                L("길게 눌러 모닥불로 옮겨 구워요.","Hold and drag to the fire to toast a treat.","長押しでたき火へ。マシュマロを焼こう。"),
                L("친구에게 옮기면 마시멜로를 나눠요.","Drag to a friend to share a marshmallow.","友だちに重ねるとおすそ分け！"));
            Row(275,L("잠깐 쉬어 가요","Time to rest","ひと休み"),
                L("텐트에 옮기면 새근새근 잠들어요.","Drop a hamster in a tent for a nap.","テントに運ぶとすやすや。"),
                L("통나무에 앉히면 발을 흔들어요.","Try the log for a little leg swing.","丸太に座ると足をぶらぶら。"));
            Row(393,L("밤의 숲 탐험","Explore the woods","夜の森を探検"),
                L("나무를 눌러 도토리를 떨어뜨려요.","Tap a tree to drop an acorn.","木をタップしてどんぐりを落とそう。"),
                L("반딧불이를 쫓고 랜턴도 껐다 켜 봐요.","Tap fireflies to chase. Try the lantern!","ホタルやランタンもタップしてね。"));
            Row(511,L("히든 이벤트 · 별똥별","Hidden event · Shooting stars","隠しイベント・流れ星"),
                L("가끔 밤하늘에 별똥별이 쏟아져요.","Sometimes stars streak across the sky.","ときどき夜空に流れ星が降るよ。"),
                L("햄찌와 함께 소원을 빌어 봐요!","Make a wish with your hamsters!","ハムちゃんと一緒にお願いしよう！"));
        }else{
        Row(157,L("햄찌와 놀기","Play with a hamster","ハムちゃんと遊ぼう"),
            L("톡 눌러 인사하고, 길게 눌러 옮겨요.","Tap to say hi. Hold and drag to move.","タップであいさつ、長押しで移動。"),
            L("그네에 태우거나 연못을 구경시켜 줘요.","Try the swing or visit the pond.","ブランコに乗せたり、池を見せたりしよう。"));
        Row(275,L("당고와 꽃 선물","Snacks and flowers","お団子と花のプレゼント"),
            L("돗자리를 누르면 당고를 먹으러 모여요.","Tap the mat for a dango picnic.","シートをタップするとお団子の時間！"),
            L("친구에게 옮겨 주면 꽃을 선물해요.","Drag a hamster to a pal to give a flower.","友だちの所へ運ぶと花を贈るよ。"));
        Row(393,L("벚나무와 오리","Trees and ducks","桜とアヒル"),
            L("벚나무를 누르면 햄찌가 꽃잎을 쫓아요.","Tap a tree to start a petal chase.","桜をタップすると花びらを追いかけるよ。"),
            L("오리를 톡 누르면 꽥꽥! 빨리 헤엄쳐요.","Tap a duck to hear it quack and zoom!","アヒルをタップすると鳴いてスイスイ！"));
        Row(511,L("히든 이벤트 · 벚꽃비","Hidden event · Petal shower","隠しイベント・桜吹雪"),
            L("가끔 정원 가득 벚꽃비가 내려요.","Sometimes petals fill the whole garden.","ときどき庭いっぱいに桜が舞うよ。"),
            L("그때 햄찌들 머리 위를 살펴봐요!","Look at the hamsters’ heads when it rains!","その時はハムちゃんの頭に注目！"));
        }
        Chip(42,639,204,58,PlayerPrefs.GetInt(PicnicGuideKey)==0
            ?L("다시 보지 않기","Don't show again","次回から表示しない")
            :L("자동 안내 켜기","Show on entry","自動表示をオン"));
        Chip(258,639,150,58,L("닫기","Close","閉じる"),true);
    }
    Texture2D picnicDuck,picnicSwing,picnicFlower;
    RoomLife.Pet pressedPet;
    float holdStart;
    void LoadPicnicArt(){
        if(picnicSwing)return;
        picnicDuck=Resources.Load<Texture2D>("PicnicDuck");
        picnicSwing=Resources.Load<Texture2D>("PicnicSwing");
        picnicFlower=Resources.Load<Texture2D>("PicnicFlower");
    }
    bool PicnicInput(bool up){
        float x=pointer.x,y=pointer.y-RoomTop;
        if(Input.GetMouseButtonDown(0)){
            pressedPet=room.Nearest(x,y);
            holdStart=Time.unscaledTime;
        }
        if(Input.GetMouseButton(0)){
            if(pressedPet!=null&&room.held==null&&Time.unscaledTime-holdStart>=.3f){
                room.PickUp(pressedPet);Sound("Tap",.32f,1.25f);
            }
            return true;
        }
        var hit=pressedPet;pressedPet=null;
        if(room.held!=null){
            if(!up){room.Release(-1,-1);return true;}
            var target=room.Target(x,y);
            room.Release(x,y);
            Sound(target==RoomLife.Activity.Picnic?"Nibble":"Land",.36f);
            return true;
        }
        if(!up||y<0||y>600||x<0||x>450)return true;
        if(SpaceMap&&hit==null){room.SpaceTap(x,y);Sound("Tap");return true;}
        if(Ocean&&hit==null){
            OceanTap(x,y);Sound("Tap",.35f,1.3f);return true;
        }
        if(Camp&&CampTap(x,y))return true;
        if(Camp&&hit==null)return false;
        if(hit!=null){
            QuestPetTap(hit.x,hit.y-hit.lift);Sound("Squeak",.24f,1.16f-.03f*hit.id);
            return true;
        }
        for(int i=0;i<2;i++){
            if(Mathf.Abs(x-room.DuckX(i))<29&&Mathf.Abs(y-room.DuckY(i))<22){
                room.duckRush=1.2f;Sound("Quack",.44f);return true;
            }
        }
        if(x<130&&y>105&&y<253){
            room.PushSwing();Sound("Tap");
        }else if(y<112||y<202&&(x<85||x>338)){
            room.ShakeTree(x);Sound("Seed",.36f);
        }else if(room.Target(x,y)==RoomLife.Activity.Picnic){
            room.InvitePicnic();Sound("Nibble",.28f);
        }else return false;
        return true;
    }
    void DrawPicnic(){
        var old=GUI.matrix;
        GUI.matrix=old*Matrix4x4.TRS(new Vector3(65,RoomTop+83),Quaternion.Euler(0,0,room.swingAngle),Vector3.one);
        GUI.DrawTexture(new Rect(-56,-5,112,168),picnicSwing);
        GUI.matrix=old;
        bool right=Mathf.Cos(room.duckPhase)>0;
        for(int i=0;i<2;i++){
            float x=room.DuckX(i),y=RoomTop+room.DuckY(i);
            GUI.DrawTextureWithTexCoords(new Rect(x-21,y-15,42,24),picnicDuck,
                right?new Rect(0,0,1,1):new Rect(1,0,-1,1));
            if(room.duckRush>0){
                for(int j=0;j<3;j++)Box(x+(right?-1:1)*(17+j*7),y+3+j%2*3,6,2,white,1);
            }
        }
        if(room.rain<=0)return;
        var color=GUI.color;
        for(int i=0;i<(room.blossomStorm?68:33);i++){
            float u=(4-room.rain-i%11*.085f)/(2.3f+i%6*.15f);
            if(u<=0||u>=1)continue;
            float span=room.blossomStorm?450:188;
            float origin=room.blossomStorm?0:Mathf.Clamp(room.rainX-span/2,0,450-span);
            float x=Mathf.Clamp(origin+Mathf.Repeat(i*.618f,1)*span+27*Mathf.Sin(i+u*8),13,437);
            float y=RoomTop+48+u*(room.blossomStorm?523:280+i%4*44);
            GUI.color=new Color(1,1,1,Mathf.Clamp01((1-u)*6));
            GUI.matrix=old*Matrix4x4.TRS(new Vector3(x,y),Quaternion.Euler(0,0,i*50+u*390),Vector3.one);
            GUI.DrawTexture(new Rect(-10,-10,20,20),petal);
        }
        GUI.matrix=old;GUI.color=color;
    }
    void DrawPicnicPet(RoomLife.Pet p,float y){
        if(p.activity==RoomLife.Activity.Picnic){
            float chew=3*Mathf.Cos(p.wait*10);
            Box(p.x-16,y+10+chew,36,3,0x9e6543,1);
            for(int i=0;i<3;i++)if(p.wait>.35f+i*.38f)
                Box(p.x-16+i*10,y+6+chew,10,10,i==0?0xff91aeu:i==1?white:0x9ad674u,5);
        }
        if(p.destination==RoomLife.Activity.Catch){
            GUI.DrawTexture(new Rect(p.tx-12+18*Mathf.Sin(p.phase*4),RoomTop+p.ty-146+12*Mathf.Cos(p.phase*4),24,24),petal);
        }else if(p.activity==RoomLife.Activity.Catch&&p.wait>1.9f){
            float t=(p.wait-1.9f)/1.1f;
            GUI.DrawTexture(new Rect(p.x+32*Mathf.Sin(t*5)-12,RoomTop+p.y-p.radius-39-90*t,24,24),petal);
        }
        if(room.blossomStorm&&room.rain>1){
            for(int i=0;i<5;i++){
                float dx=(i-2)*p.radius*.36f;
                GUI.DrawTexture(new Rect(p.x+dx-10,y+p.radius*.35f+(i%2)*4,20,20),petal);
            }
        }
        if(p.blossom>0){
            float fall=Mathf.Clamp01(1-p.blossom*2);
            GUI.DrawTexture(new Rect(p.x+p.radius*.48f-11+18*fall,y-p.radius-6+44*fall,23,23),picnicFlower);
        }
    }
    void DrawHeldPet(){
        float x=Mathf.Clamp(pointer.x,40,410),y=Mathf.Clamp(pointer.y-43,RoomTop+42,RoomTop+555);
        var target=room.Target(pointer.x,pointer.y-RoomTop);
        string hint=target switch {
            RoomLife.Activity.Swing=>L("그네 타기","Ride the swing","ブランコ"),
            RoomLife.Activity.Picnic=>L("당고 피크닉","Dango picnic","お団子ピクニック"),
            RoomLife.Activity.Pond=>L("오리 구경하기","Watch the ducks","アヒルを見よう"),
            RoomLife.Activity.Catch=>L("꽃잎 잡기","Catch a petal","花びらキャッチ"),
            RoomLife.Activity.Roast=>L("마시멜로 굽기","Toast a marshmallow","マシュマロを焼く"),
            RoomLife.Activity.Log=>L("통나무에 앉기","Sit on the log","丸太に座る"),
            RoomLife.Activity.Tent=>L("낮잠 자기","Take a nap","お昼寝"),
            RoomLife.Activity.Crown=>L("진주 왕좌","Pearl throne","真珠の玉座"),
            RoomLife.Activity.Shell=>L("조개에서 낮잠","Seashell nap","貝のお昼寝"),
            RoomLife.Activity.Dance=>L("해파리와 춤추기","Jellyfish dance","クラゲとダンス"),
            RoomLife.Activity.Fish=>L("물고기와 놀기","Play with fish","魚と遊ぶ"),
            RoomLife.Activity.Orbit=>L("행성 한 바퀴","Orbit the planet","惑星をひと回り"),
            RoomLife.Activity.Moon=>L("행성에서 낮잠","Planet nap","惑星でお昼寝"),
            RoomLife.Activity.Launch=>L("로켓 발사","Blast off","ロケット発射"),
            RoomLife.Activity.Float=>SpaceMap?L("무중력 점프","Zero-g hop","無重力ジャンプ"):L("물방울 타기","Bubble ride","泡に乗る"),
            RoomLife.Activity.Friend=>SpaceMap?L("별 선물하기","Give a star","星を贈る"):Ocean?L("진주 선물하기","Give a pearl","真珠を贈る"):Camp?L("마시멜로 나누기","Share a marshmallow","マシュマロを分ける"):L("꽃 선물하기","Give a flower","花をプレゼント"),
            _=>L("어디서 놀까?","Where to play?","どこで遊ぶ？")
        };
        Pic(room.held.id,x,y,room.held.radius*1.14f,5*Mathf.Sin(Time.unscaledTime*5),Bowl.Ball.Face.Happy);
        Label(24,702,402,42,hint,21,AccentColor);
        Label(24,742,402,32,L("원하는 곳에서 손을 떼세요","Release to put your hamster down.","好きな場所で指を離してね"),15,InkColor);
    }
}
