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
            return page==Page.Maps?(previewMap==Theme.Upcoming?Theme.Space:previewMap):selectedMap;
        }
    }
    bool Garden=>CurrentMap==Theme.Garden;
    bool Camp=>CurrentMap==Theme.Camp;
    bool SpaceMap=>CurrentMap==Theme.Space;
    Texture2D spaceSky,spaceBowl,spaceRocket;
    bool Ocean=>CurrentMap==Theme.Ocean;
    // Shared surfaces and text for rankings, profile editing and the hamster room.
    uint PanelColor=>SpaceMap?0xf4f0ffu:Ocean?0xeefffeu:Camp?0x252849u:Garden?0xfff6f8u:white;
    uint CardColor=>SpaceMap?0xe1d9ffu:Ocean?0xd0f4f3u:Camp?0x393f6du:Garden?0xffe3edu:0xffeed7u;
    uint SoftColor=>SpaceMap?0xcfc2ffu:Ocean?0xa0e6e4u:Camp?0x464f83u:Garden?0xffd2e2u:0xffdfaau;
    uint SelectedColor=>SpaceMap?0xffcee9u:Ocean?0x83d5dcu:Camp?0x50578du:Garden?0xffb8d1u:0xffc174u;
    uint InkColor=>SpaceMap?0x332754u:Ocean?0x164260u:Camp?0xf3f3ffu:Garden?0x663449u:brown;
    uint AccentColor=>SpaceMap?0x6336a2u:Ocean?0x00676cu:Camp?0xffd581u:Garden?0xb23765u:0xb34339u;
    const uint apricot=0xffb578,apricotShadow=0xcb8051,apricotInk=0x59331f;
    uint ActionColor=>SpaceMap?0x6743bau:Ocean?0x05747fu:Camp?0xffd581u:Garden?0xbe416du:apricot;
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
    void InitMaps(){
#if UNITY_EDITOR || UNITY_IOS
        LoadSeeds();
#endif
        int id=PlayerPrefs.GetInt("ham.map",PlayerPrefs.GetInt("ham.garden",0)==1?1:0);
        selectedMap=id>=0&&id<MapCount&&MapUnlocked((Theme)id)?(Theme)id:Theme.Home;
        spaceRocket=Resources.Load<Texture2D>("SpaceRocket");
        spaceSky=Resources.Load<Texture2D>("Space");
        spaceBowl=Resources.Load<Texture2D>("SpaceBowl");
        oceanSky=Resources.Load<Texture2D>("Ocean");
        oceanBowl=Resources.Load<Texture2D>("OceanBowl");
        bubble=Resources.Load<Texture2D>("OceanBubble");
        jelly=Resources.Load<Texture2D>("OceanJelly");
        fish=Resources.Load<Texture2D>("OceanFish");
        campSky=Resources.Load<Texture2D>("Camp");
        campBowl=Resources.Load<Texture2D>("CampBowl");
        gardenSky=Resources.Load<Texture2D>("Garden");
        gardenBowl=Resources.Load<Texture2D>("GardenBowl");
        petal=Resources.Load<Texture2D>("Petal");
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
    Rect MapButton(int i)=>i<2?new Rect(i==0?59:331,460,60,54):new Rect(previewMap==Theme.Upcoming?143:i==2?55:231,593,164,57);
    int MapButtonCount=>previewMap==Theme.Upcoming?3:4;
    void MapInput(){
#if UNITY_EDITOR || UNITY_IOS
        if(Input.GetMouseButtonDown(0)&&SeedBalanceRect.Contains(pointer)){
            pressed=4;return;
        }
        if(pressed==4&&Input.GetMouseButtonUp(0)){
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
        if(choice==3&&hit==3&&!CanApplyMap&&SeedCost(previewMap)>0){OpenSeeds(true);return;}
#endif
        if(choice<0||choice!=hit||choice==3&&!CanApplyMap)return;
        Sound("Tap",.34f);
        if(choice<2){previewMap=NextPreview(previewMap,choice==0?-1:1);return;}
        if(choice==3){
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
    void DrawMaps(){
        DrawFriends();
        uint accent=SpaceMap||Ocean?ActionColor:Camp?0x56559eu:Garden?0xce5079u:apricotInk;
        uint applyColor=CurrentMap==Theme.Home?apricot:accent;
        uint applyInk=CurrentMap==Theme.Home?apricotInk:white;
        uint light=SpaceMap||Ocean?SoftColor:Camp?0xe1e2ffu:Garden?0xffdae6u:0xffdfaa;
        Box(32,404,386,275,0x814457,32,.25f);
        Box(32,398,386,275,SpaceMap||Ocean?PanelColor:white,32);
#if UNITY_EDITOR || UNITY_IOS
        DrawSeedBalance(accent,light);
#else
        Label(50,408,350,42,TMaps,20,accent);
#endif
        if(previewMap==Theme.Upcoming){
            Label(119,455,212,63,L("업데이트 예정","Coming Soon","近日公開"),24,accent);
            Label(42,519,366,35,L("새로운 맵을 준비하고 있어요!","A new map is on the way!","新しいマップを準備中だよ！"),16,InkColor);
            for(int i=-1;i<=1;i++)Glint(225+i*26,569,i==0?11:6);
        }else DrawMapDetails(accent,light);
        for(int i=0;i<MapButtonCount;i++){
            var r=MapButton(i);
            bool disabled=i==3&&!CanApplyMap;
#if UNITY_EDITOR || UNITY_IOS
            if(disabled&&SeedCost(previewMap)>0){
                Box(r.x,r.y,r.width,r.height,applyColor,22);
                Pic(Bowl.Seed,r.x+23,r.y+28,12);
                Label(r.x+40,r.y,116,r.height,SeedText(SeedCost(previewMap)),17,applyInk);
                continue;
            }
#endif
            if(pressed==i&&!disabled)r.y+=3;
            Box(r.x,r.y,r.width,r.height,disabled?0xe9ded9u:i==3?applyColor:light,22);
            string text=i==0?"<":i==1?">":i==2?TBack:disabled?TLocked:L("적용하기","Apply","決定");
            Label(r.x,r.y,r.width,r.height,text,i<2?26:18,i==3&&!disabled?applyInk:brown);
        }
#if UNITY_EDITOR || UNITY_IOS
        if(seedDialog)DrawSeedDialog();
#endif
    }
    void DrawMapDetails(uint accent,uint light){
        int goal=Goal(previewMap);
        string name=MapName(previewMap);
        Label(119,455,212,63,name,24);
        string status=goal>0?L("최고 기록 "+goal+"점 달성 시 해금","Reach "+goal+" points in one game","最高スコア"+goal+"点で解放"):
            L("처음부터 이용할 수 있어요","Available from the start","最初から遊べます");
        if(previewMap==selectedMap)status=L("사용 중인 맵이에요","Current map","使用中のマップです");
        else if(goal>0&&CanApplyMap)status=L(name+"을 열었어요!",name+" unlocked!",name+"が開きました！");
        Label(42,519,366,35,status,16);
        if(!CanApplyMap){
            Box(90,564,180,9,light,4);
            if(best>0)Box(90,564,180f*best/goal,9,accent,4);
            Label(274,550,102,34,best+" / "+goal,14,accent);
        }
    }
}
