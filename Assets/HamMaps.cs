using UnityEngine;

public partial class HamGame {
    enum Theme { Home, Garden, Camp, Ocean, Space, Upcoming }
    const int MapCount=(int)Theme.Space+1;
    const int PreviewCount=MapCount+1;
    static Theme NextPreview(Theme map,int direction)=>(Theme)(((int)map+direction+PreviewCount)%PreviewCount);
    static Theme NextMap(Theme map,int direction)=>(Theme)(((int)map+direction+MapCount)%MapCount);
    Theme selectedMap,previewMap;
#if UNITY_EDITOR
    Theme? editorMap,practiceMap;
    void CycleEditorMap(bool restore){
        Theme next=page==Page.Maps?NextPreview(previewMap,1):NextMap(CurrentMap,1);
        if(page==Page.Maps)previewMap=restore?selectedMap:next;
        else if(testing)practiceMap=restore?(Theme?)null:next;
        else editorMap=restore?(Theme?)null:next;
        if(room!=null||page==Page.Help&&helpTab==2)LoadRoomArt();
    }
#endif
    Theme CurrentMap {
        get {
#if UNITY_EDITOR
            if(testing&&practiceMap.HasValue)return practiceMap.Value;
            if(testing&&saved.page==Page.Maps)return previewMap;
            if(page!=Page.Maps&&editorMap.HasValue)return editorMap.Value;
#endif
            return page==Page.Maps?previewMap:selectedMap;
        }
    }
    bool Garden=>CurrentMap==Theme.Garden;
    bool Camp=>CurrentMap==Theme.Camp;
    bool SpaceMap=>CurrentMap==Theme.Space;
    Texture2D spaceSky,spaceBowl,spaceRocket;
    bool Ocean=>CurrentMap==Theme.Ocean;
    // Shared surfaces and text for rankings, profile editing and the hamster room.
    uint PanelColor=>CurrentMap==Theme.Upcoming?0xfffbefu:SpaceMap?0xf4f0ffu:Ocean?0xeefffeu:Camp?0x252849u:Garden?0xfff6f8u:white;
    uint CardColor=>CurrentMap==Theme.Upcoming?0xe4f7efu:SpaceMap?0xe1d9ffu:Ocean?0xd0f4f3u:Camp?0x393f6du:Garden?0xffe3edu:0xffeed7u;
    uint SoftColor=>CurrentMap==Theme.Upcoming?0xb9e9dbu:SpaceMap?0xcfc2ffu:Ocean?0xa0e6e4u:Camp?0x464f83u:Garden?0xffd2e2u:0xffdfaau;
    uint SelectedColor=>SpaceMap?0xffcee9u:Ocean?0x83d5dcu:Camp?0x50578du:Garden?0xffb8d1u:0xffc174u;
    uint InkColor=>SpaceMap?0x332754u:Ocean?0x164260u:Camp?0xf3f3ffu:Garden?0x663449u:brown;
    uint AccentColor=>CurrentMap==Theme.Upcoming?0x206b64u:SpaceMap?0x6336a2u:Ocean?0x00676cu:Camp?0xffd581u:Garden?0xb23765u:0xb34339u;
    const uint apricot=0xffb578,apricotShadow=0xcb8051,apricotInk=0x59331f;
    uint ActionColor=>CurrentMap==Theme.Upcoming?0x248778u:SpaceMap?0x6743bau:Ocean?0x05747fu:Camp?0xffd581u:Garden?0xbe416du:apricot;
    uint ActionInk=>Camp?0x302e55u:CurrentMap==Theme.Home?apricotInk:white;
    uint OutlineColor=>SpaceMap?0x8973eau:Ocean?0x42b8beu:Camp?0x99ace5u:Garden?0xef90b1u:0xb37753u;
    static int Goal(Theme map)=>map==Theme.Space?10000:map==Theme.Ocean?4500:map==Theme.Camp?2000:map==Theme.Garden?500:0;
    bool MapUnlocked(Theme map){
        if(map==Theme.Upcoming)return false;
#if UNITY_EDITOR || UNITY_IOS
        if(seedWallet.Owns(map))return true;
#endif
        return best>=Goal(map);
    }
    bool CanApplyMap=>MapUnlocked(previewMap);
    Texture2D campSky,campBowl;
    Texture2D oceanSky,oceanBowl,bubble,jelly,fish;
    Texture2D gardenSky,gardenBowl,petal;
    string TMaps=>L("맵 선택","Choose map","マップ選択");
    void InitMaps(StartupAssets assets){
#if UNITY_EDITOR || UNITY_IOS
        LoadSeeds();
#endif
        int id=PlayerPrefs.GetInt("ham.map",PlayerPrefs.GetInt("ham.garden",0)==1?1:0);
        selectedMap=id>=0&&id<MapCount&&MapUnlocked((Theme)id)?(Theme)id:Theme.Home;
        assets.Add<Texture2D>("SpaceRocket",t=>spaceRocket=t);
        if(SpaceMap)spaceSky=Resources.Load<Texture2D>("Space");else assets.Add<Texture2D>("Space",t=>spaceSky=t);
        assets.Add<Texture2D>("SpaceBowl",t=>spaceBowl=t);
        if(Ocean)oceanSky=Resources.Load<Texture2D>("Ocean");else assets.Add<Texture2D>("Ocean",t=>oceanSky=t);
        assets.Add<Texture2D>("OceanBowl",t=>oceanBowl=t);
        if(Ocean)bubble=Resources.Load<Texture2D>("OceanBubble");else assets.Add<Texture2D>("OceanBubble",t=>bubble=t);
        if(Ocean)jelly=Resources.Load<Texture2D>("OceanJelly");else assets.Add<Texture2D>("OceanJelly",t=>jelly=t);
        if(Ocean)fish=Resources.Load<Texture2D>("OceanFish");else assets.Add<Texture2D>("OceanFish",t=>fish=t);
        if(Camp)campSky=Resources.Load<Texture2D>("Camp");else assets.Add<Texture2D>("Camp",t=>campSky=t);
        assets.Add<Texture2D>("CampBowl",t=>campBowl=t);
        if(Garden)gardenSky=Resources.Load<Texture2D>("Garden");else assets.Add<Texture2D>("Garden",t=>gardenSky=t);
        assets.Add<Texture2D>("GardenBowl",t=>gardenBowl=t);
        if(Garden)petal=Resources.Load<Texture2D>("Petal");else assets.Add<Texture2D>("Petal",t=>petal=t);
    }
    void OceanLife(bool inside,bool roomView=false){
        float t=roomView?room.seaTime:Time.unscaledTime;
        float topY=roomView?RoomTop:0;
        var color=GUI.color;
        if(!inside){
            for(int i=0;i<2;i++){
                float phase=t*1.45f+i*3;
                var center=JellyCenter(t,i,roomView);
                float cx=center.x,cy=topY+center.y;
                float w=68+5*Mathf.Sin(phase),h=74-4*Mathf.Sin(phase);
                GUI.DrawTexture(new Rect(cx-w/2,cy-h/2,w,h),jelly);
            }
            for(int i=0;i<4;i++){
                bool right=i<2;
                var center=SeaFish(t,i,roomView);
                float w=34+3*Mathf.Cos(5*t+i);
                GUI.DrawTextureWithTexCoords(new Rect(center.x-w/2,topY+center.y-10,w,20),fish,
                    right?new Rect(0,0,1,1):new Rect(1,0,-1,1));
            }
        }
        for(int i=0;i<(inside?8:22);i++){
            float u=Mathf.Repeat(t*(.044f+i%4*.014f)+i*.618f,1);
            float x=50+i*83%348+12*Mathf.Sin(t*1.4f+i);
            float y=inside?Mathf.Lerp(669,154,u):topY+Mathf.Lerp(roomView?565:735,22,u);
            float size=7+i*7%17;
            GUI.color=new Color(1,1,1,Mathf.Min(1,Mathf.Min(u,1-u)*9)*(inside?.48f:.84f));
            GUI.DrawTexture(new Rect(x-size/2,y-size/2,size,size),bubble);
        }
        GUI.color=color;
    }
    void NightLights(bool inside,bool roomView=false){
        float t=Time.unscaledTime;
        var old=GUI.matrix;
        if(!inside){
            float topY=roomView?RoomTop:0;
            float fireX=roomView?226:390,fireY=topY+(roomView?161:602);
            for(int i=0;i<5;i++){
                float u=Mathf.Repeat(t*.66f+i*.2f,1);
                Box(fireX+9*Mathf.Sin(5*u+i),fireY-u*41,3,4,0xffd276,1.5f,1-u);
            }
            float flight=Mathf.Repeat(t+3,10);
            if(!roomView&&flight<1){
                GUI.matrix=old*Matrix4x4.TRS(new Vector3(334-flight*222,topY+13+flight*90),Quaternion.Euler(0,0,-22),Vector3.one);
                for(int j=0;j<12;j++)Box(j*5,0,6,2,0xfff7d0,1,(1-j/12f)*Mathf.Sin(flight*Mathf.PI));
                Glint(0,0,6*Mathf.Sin(flight*Mathf.PI));
                GUI.matrix=old;
            }
        }
        if(roomView)return;
        for(int i=0;i<(inside?7:17);i++){
            float u=t*(.5f+i%4*.13f)+i*5.4f;
            float x=46+(i*107)%355+16*Mathf.Sin(u);
            float y=(inside?166:roomView?RoomTop+182:325)+(i*71)%(inside?477:roomView?390:429)+13*Mathf.Cos(u*1.3f);
            float a=(.55f+.45f*Mathf.Cos(u*2))*(inside?.45f:1);
            Box(x-6,y-6,12,12,0xffed99,6,.22f*a);
            Box(x-2,y-2,4,4,0xfffba1,2,a);
        }
    }
    void DrawGarden(){
        GUI.DrawTexture(FullScreenRect,gardenSky,ScaleMode.ScaleAndCrop);
        Petals(false);
    }
    void Petals(bool inside,bool roomView=false){
        var matrix=GUI.matrix;
        var color=GUI.color;
        float t=Time.unscaledTime;
        int count=roomView?11:inside?6:21;
        for(int i=0;i<count;i++){
            float phase=i*2.37f;
            float u=Mathf.Repeat(t*(.044f+.009f*(i%5))+i*.618f,1);
            float x=58+Mathf.Repeat(i*127,330)+24*Mathf.Sin(t*.9f+phase);
            float y=roomView?RoomTop+Mathf.Lerp(14,586,u):inside?Mathf.Lerp(150,671,u):Mathf.Lerp(10,790,u);
            float size=inside?10:14+i%4*2;
            GUI.color=new Color(1,1,1,Mathf.Clamp01(Mathf.Min(u,1-u)*9)*(inside?.42f:.97f));
            GUI.matrix=matrix*Matrix4x4.TRS(new Vector3(x,y),Quaternion.Euler(0,0,phase*60+t*43),Vector3.one);
            GUI.DrawTexture(new Rect(-size/2,-size/2,size,size),petal);
        }
        GUI.matrix=matrix;GUI.color=color;
    }
    const int MapBack=PreviewCount,MapApply=MapBack+1,MapBalance=MapApply+1;
    Rect MapButton(int i)=>i<PreviewCount
        ?new Rect(40+i%2*190,161+i/2*135,180,125)
        :new Rect(previewMap==Theme.Upcoming?136:i==MapBack?40:230,702,180,54);
    int MapButtonCount=>previewMap==Theme.Upcoming?MapApply:MapApply+1;
    void MapInput(){
#if UNITY_EDITOR || UNITY_IOS
        if(Input.GetMouseButtonDown(0)&&SeedBalanceRect.Contains(pointer)){
            pressed=MapBalance;return;
        }
        if(pressed==MapBalance&&Input.GetMouseButtonUp(0)){
            pressed=-1;
            if(SeedBalanceRect.Contains(pointer))OpenSeeds(false);
            return;
        }
#endif
        if(Input.GetKeyDown(KeyCode.Escape)){pressed=-1;page=Page.Home;return;}
        int hit=-1;
        for(int i=0;i<MapButtonCount;i++)if(MapButton(i).Contains(pointer))hit=i;
        if(Input.GetMouseButtonDown(0))pressed=hit;
        if(!Input.GetMouseButtonUp(0))return;
        int choice=pressed;pressed=-1;
#if UNITY_EDITOR || UNITY_IOS
        if(choice==MapApply&&hit==MapApply&&!CanApplyMap&&SeedCost(previewMap)>0){OpenSeeds(true);return;}
#endif
        if(choice<0||choice!=hit||choice==MapApply&&!CanApplyMap)return;
        Sound("Tap",.34f);
        if(choice<PreviewCount){previewMap=(Theme)choice;return;}
        if(choice==MapApply){
#if UNITY_EDITOR
            editorMap=null;
#endif
            selectedMap=previewMap;
            PlayerPrefs.SetInt("ham.map",(int)selectedMap);
            PlayerPrefs.Save();
        }
        page=Page.Home;
    }
    string MapName(Theme map)=>map==Theme.Space?L("은하수 놀이터","Galaxy Playground","銀河の遊び場"):map==Theme.Ocean?L("몽환적인 바닷속","Dreamy Ocean","夢の海底"):map==Theme.Camp?L("별빛 캠핑장","Starlight Camp","星空キャンプ"):map==Theme.Garden?L("벚꽃 정원","Cherry Garden","桜の庭"):L("햄찌네 집","Hamster Home","ハムのおうち");
    void SkyCloud(float x,float y,float s){
        Box(x-52*s,y,104*s,25*s,0xd9f4ed,13*s);
        Box(x-52*s,y-4*s,104*s,25*s,white,13*s);
        Box(x-34*s,y-18*s,39*s,36*s,white,18*s);
        Box(x-13*s,y-30*s,47*s,48*s,white,23*s);
    }
    void BalloonGift(float x,float y,float s){
        void Part(float u,float v,float w,float h,uint color,float radius)=>
            Box(x+u*s,y+v*s,w*s,h*s,color,radius*s);
        for(int d=-1;d<=1;d+=2){
            Part(d*10-1,-4,2,19,0x955439,1);
            Part(d*12-13,-28,26,30,0xe38e57,13);
            Part(d*12-11,-26,22,26,0xffdb77,11);
        }
        Part(-15,-38,30,36,0xd55e67,15);
        Part(-13,-36,26,31,0xff919b,13);
        Part(-9,-31,6,9,0xffe9de,3);
        Part(-4,-5,8,5,0xd55e67,2);
        Part(-18,12,36,26,0xb45f45,5);
        Part(-16,14,32,22,0xffcf74,4);
        Part(-21,8,42,10,0xb45f45,3);
        Part(-19,10,38,6,0xffea9b,2);
        Part(-4,10,8,26,0xf56d74,1);
    }
    void DrawUpcomingSky(){
        var b=FullScreenRect;
        float t=Time.unscaledTime;
        Box(b.x,b.y,b.width,b.height,0x9be3df);
        for(int i=0;i<8;i++){
            float u=Mathf.Repeat(i*.387f+t*(.009f+.002f*(i%3)),1);
            SkyCloud(b.x-90+(b.width+180)*u,b.y+b.height*(i+.4f)/8,.74f+i%3*.4f);
        }
        // Keep the parcel outside the picker even on a narrow phone.
        float margin=24-b.x;
        if(margin>132){
            BalloonGift(b.x+margin*.5f,432+12*Mathf.Sin(t),1.65f);
            BalloonGift(b.xMax-margin*.5f,246+9*Mathf.Sin(t+.8f),1.25f);
        }else BalloonGift(225,36+b.y*.5f+3*Mathf.Sin(t),.78f);
        SkyCloud(97,765+5*Mathf.Sin(t*.6f),1.35f);
        SkyCloud(362,791,1.65f);
    }
    void DrawMapCard(Theme map){
        var r=MapButton((int)map);
        if(pressed==(int)map)r.y+=2;
        bool focus=map==previewMap;
        float x=r.x,y=r.y;
        Box(x,y,180,125,focus?ActionColor:SoftColor,19);
        Box(x+4,y+4,172,117,CardColor,15);
        if(map==Theme.Upcoming){
            Box(x+7,y+7,166,61,0x9be3df,12);
            SkyCloud(x+39,y+45,.46f);
            SkyCloud(x+139,y+29,.39f);
            BalloonGift(x+90,y+37+(focus?2*Mathf.Sin(Time.unscaledTime*2):0),.70f);
            Label(x,y+72,180,40,L("업데이트 예정","Coming Soon","近日公開"),16,InkColor);
            return;
        }
        var sky=map==Theme.Space?spaceSky:map==Theme.Ocean?oceanSky:map==Theme.Camp?campSky:map==Theme.Garden?gardenSky:null;
        if(sky)GUI.DrawTexture(new Rect(x+7,y+7,166,61),sky,ScaleMode.ScaleAndCrop,true,0,Color.white,0,12);
        else Box(x+7,y+7,166,61,0xffdb9a,12);
        Pic((int)map, x+90,y+38,25,0,focus?Bowl.Ball.Face.Happy:Bowl.Ball.Face.Open);
        if(focus){
            Box(x+145,y+12,23,23,ActionColor,12);
            Box(x+152,y+19,9,9,ActionInk,5);
        }
        Label(x+5,y+69,170,26,MapName(map),16,InkColor);
        string state=map==selectedMap?L("사용 중","Current","使用中"):MapUnlocked(map)?L("해금 완료","Unlocked","解放済み"):L(Goal(map)+"점에 해금",Goal(map)+" pts to unlock",Goal(map)+"点で解放");
        Label(x+5,y+94,170,23,state,13,AccentColor);
    }
    string MapActivity(Theme map)=>map switch {
        Theme.Home=>L("햄찌를 톡 눌러 인사를 나눠요!","Tap a hamster to say hello!","ハムをタップしてあいさつしよう！"),
        Theme.Garden=>L("벚나무를 흔들고 햄찌들과 봄 소풍을 즐겨요!","Shake the cherry trees and enjoy a picnic!","桜の木をゆらして、ハムとお花見しよう！"),
        Theme.Camp=>L("랜턴을 켜고 반딧불이와 놀아요!","Light the lantern and play with fireflies!","ランタンを灯してホタルと遊ぼう！"),
        Theme.Ocean=>L("해파리와 산호를 톡톡 눌러 바닷속을 탐험해요!","Tap jellyfish and coral to explore the sea!","クラゲやサンゴをタップして海を探検しよう！"),
        Theme.Space=>L("로켓을 날리고 신비로운 행성을 탐험해요!","Launch a rocket and explore new planets!","ロケットを飛ばして惑星を探検しよう！"),
        _=>L("새로운 맵을 준비하고 있어요!","A new map is on the way!","新しいマップを準備中だよ！")
    };
    void DrawMaps(){
        Box(24,86,402,692,0x26132e,30,.23f);
        Box(24,80,402,692,PanelColor,30);
#if UNITY_EDITOR || UNITY_IOS
        DrawSeedBalance(AccentColor,SoftColor);
#else
        Label(50,96,350,47,TMaps,22,AccentColor);
#endif
        for(int i=0;i<PreviewCount;i++)DrawMapCard((Theme)i);
        bool soon=previewMap==Theme.Upcoming;
        Box(40,565,370,61,CardColor,17);
        Label(49,568,352,25,L("새로운 맵을 열어보세요!","Unlock new maps!","新しいマップを開こう！"),16,AccentColor);
        Label(47,593,356,28,L("맵마다 특별한 놀거리와 숨겨진 이벤트가 있어요!","Discover new activities and hidden events!","マップごとに楽しい遊びや隠しイベントがあるよ！"),14,InkColor);
        bool locked=!soon&&!CanApplyMap;
        Label(40,locked?628:642,370,34,MapActivity(previewMap),16,InkColor);
        if(locked){
            int goal=Goal(previewMap);
            Label(46,662,179,28,L("최고 기록 ","Best score ","最高スコア ")+best+" / "+goal,14,AccentColor);
            Box(233,672,170,9,SoftColor,4);
            if(best>0)Box(233,672,170f*best/goal,9,AccentColor,4);
        }
        for(int i=MapBack;i<MapButtonCount;i++){
            var r=MapButton(i);
            bool apply=i==MapApply;
            if(pressed==i)r.y+=3;
#if UNITY_EDITOR || UNITY_IOS
            if(apply&&!CanApplyMap&&SeedCost(previewMap)>0){
                Box(r.x,r.y,r.width,r.height,ActionColor,22);
                Pic(Bowl.Seed,r.x+27,r.y+27,12);
                Label(r.x+42,r.y,128,r.height,SeedText(SeedCost(previewMap)),17,ActionInk);
                continue;
            }
#endif
            bool active=apply&&CanApplyMap;
            Box(r.x,r.y,r.width,r.height,active?ActionColor:SoftColor,22);
            Label(r.x,r.y,r.width,r.height,!apply?TBack:active?L("적용하기","Apply","決定"):TLocked,18,active?ActionInk:InkColor);
        }
#if UNITY_EDITOR || UNITY_IOS
        if(seedDialog)DrawSeedDialog();
#endif
    }
}
