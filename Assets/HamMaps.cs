using UnityEngine;

public partial class HamGame {
    enum Theme { Home, Garden, Camp }
    Theme selectedMap,previewMap;
    Theme CurrentMap {
        get {
#if UNITY_EDITOR
            if(testing&&saved.page==Page.Maps)return previewMap;
#endif
            return page==Page.Maps?previewMap:selectedMap;
        }
    }
    bool Garden=>CurrentMap==Theme.Garden;
    bool Camp=>CurrentMap==Theme.Camp;
    static int Goal(Theme map)=>map==Theme.Camp?2000:map==Theme.Garden?500:0;
    bool CanApplyMap=>best>=Goal(previewMap);
    Texture2D campSky,campBowl;
    Texture2D gardenSky,gardenBowl,petal;
    string TMaps=>L("맵 선택","Choose map","マップ選択");
    void InitMaps(){
        int id=PlayerPrefs.GetInt("ham.map",PlayerPrefs.GetInt("ham.garden",0)==1?1:0);
        selectedMap=id>=0&&id<=2&&best>=Goal((Theme)id)?(Theme)id:Theme.Home;
        campSky=Resources.Load<Texture2D>("Camp");
        campBowl=Resources.Load<Texture2D>("CampBowl");
        gardenSky=Resources.Load<Texture2D>("Garden");
        gardenBowl=Resources.Load<Texture2D>("GardenBowl");
        petal=Resources.Load<Texture2D>("Petal");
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
            if(flight<1){
                GUI.matrix=old*Matrix4x4.TRS(new Vector3(334-flight*222,topY+13+flight*90),Quaternion.Euler(0,0,-22),Vector3.one);
                for(int j=0;j<12;j++)Box(j*5,0,6,2,0xfff7d0,1,(1-j/12f)*Mathf.Sin(flight*Mathf.PI));
                Glint(0,0,6*Mathf.Sin(flight*Mathf.PI));
                GUI.matrix=old;
            }
        }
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
        GUI.DrawTexture(new Rect(0,0,450,800),gardenSky);
        Petals(false);
    }
    void Petals(bool inside){
        var matrix=GUI.matrix;
        var color=GUI.color;
        float t=Time.unscaledTime;
        int count=inside?6:21;
        for(int i=0;i<count;i++){
            float phase=i*2.37f;
            float u=Mathf.Repeat(t*(.044f+.009f*(i%5))+i*.618f,1);
            float x=58+Mathf.Repeat(i*127,330)+24*Mathf.Sin(t*.9f+phase);
            float y=inside?Mathf.Lerp(150,671,u):Mathf.Lerp(10,790,u);
            float size=inside?10:14+i%4*2;
            GUI.color=new Color(1,1,1,Mathf.Clamp01(Mathf.Min(u,1-u)*9)*(inside?.42f:.97f));
            GUI.matrix=matrix*Matrix4x4.TRS(new Vector3(x,y),Quaternion.Euler(0,0,phase*60+t*43),Vector3.one);
            GUI.DrawTexture(new Rect(-size/2,-size/2,size,size),petal);
        }
        GUI.matrix=matrix;GUI.color=color;
    }
    Rect MapButton(int i)=>i<2?new Rect(i==0?59:331,460,60,54):new Rect(i==2?55:231,593,164,57);
    void MapInput(){
        if(Input.GetKeyDown(KeyCode.Escape)){pressed=-1;page=Page.Home;return;}
        int hit=-1;
        for(int i=0;i<4;i++)if(MapButton(i).Contains(pointer))hit=i;
        if(Input.GetMouseButtonDown(0))pressed=hit;
        if(!Input.GetMouseButtonUp(0))return;
        int choice=pressed;pressed=-1;
        if(choice<0||choice!=hit||choice==3&&!CanApplyMap)return;
        Sound("Tap",.34f);
        if(choice<2){previewMap=(Theme)(((int)previewMap+(choice==0?2:1))%3);return;}
        if(choice==3){
            selectedMap=previewMap;
            PlayerPrefs.SetInt("ham.map",(int)selectedMap);
            PlayerPrefs.Save();
        }
        page=Page.Home;
    }
    void DrawMaps(){
        DrawFriends();
        uint accent=Camp?0x56559eu:Garden?0xce5079u:berry;
        uint light=Camp?0xe1e2ffu:Garden?0xffdae6u:0xffdfaa;
        Box(32,404,386,275,0x814457,32,.25f);
        Box(32,398,386,275,white,32);
        Label(50,408,350,42,TMaps,20,accent);
        int goal=Goal(previewMap);
        string name=Camp?L("별빛 캠핑장","Starlight Camp","星空キャンプ"):Garden?L("벚꽃 정원","Cherry Garden","桜の庭"):L("햄찌네 집","Hamster Home","ハムのおうち");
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
        for(int i=0;i<4;i++){
            var r=MapButton(i);
            bool disabled=i==3&&!CanApplyMap;
            if(pressed==i&&!disabled)r.y+=3;
            Box(r.x,r.y,r.width,r.height,disabled?0xe9ded9u:i==3?accent:light,22);
            string text=i==0?"<":i==1?">":i==2?TBack:disabled?TLocked:L("적용하기","Apply","決定");
            Label(r.x,r.y,r.width,r.height,text,i<2?26:18,i==3&&!disabled?white:brown);
        }
    }
}
