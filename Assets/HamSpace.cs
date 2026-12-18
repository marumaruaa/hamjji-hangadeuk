using UnityEngine;

public partial class HamGame {
    void SpaceStars(float topY){
        float t=Time.unscaledTime;
        for(int i=0;i<16;i++){
            float x=14+i*139%418,y=topY+14+i*97%(topY>0?157:664);
            Glint(x,y,3+3*Mathf.Sin(t*1.7f+i*9));
        }
    }
    string SpaceWords()=>room.line switch {
        RoomLife.Line.Orbit=>L("행성 한 바퀴!","In orbit!","ぐるっと一周！"),
        RoomLife.Line.Moon=>L("구름보다 포근해…","So cozy…","ふわふわ…"),
        RoomLife.Line.Launch=>L("셋, 둘, 하나, 발사!","3, 2, 1, go!","３、２、１、発射！"),
        RoomLife.Line.Float=>L("발이 안 닿아!","I'm floating!","浮いてる！"),
        RoomLife.Line.Stardust=>L("이 별은 네 거야!","A star for you!","星をどうぞ！"),
        RoomLife.Line.Visitor=>room.wish switch {
            0=>L("누구세요?","Who's there?","だあれ？"),
            1=>L("우주 친구다!","A space pal!","宇宙の友だち！"),
            2=>L("나도 데려가!","Take me too!","一緒に行く！"),
            3=>L("둥실둥실~","Wheeee!","ふわふわ〜"),
            4=>L("씨앗도 먹을래?","Want a seed?","種も食べる？"),
            _=>L("안녕, 지구야!","Hello, Earth!","地球だ！")
        },
        RoomLife.Line.Personal=>room.speaker.id%2==0?L("별 따러 갈래?","Catch a star?","星を取りに行く？"):L("달에 집을 짓자!","A moon house!","月に家を作ろう！"),
        _=>HomeWords()
    };
    void DrawRocket(){
        foreach(var p in room.pets)if(p.activity==RoomLife.Activity.Launch)return;
        GUI.DrawTexture(new Rect(329,RoomTop+100,74,93),spaceRocket);
    }
    readonly Texture2D[] spaceGuests=new Texture2D[3];
    const string ParcelDayKey="ham.space.parcelDay";
    const int ParcelReward=30;
    bool parcelPaid;
#if UNITY_EDITOR
    int skyPreview;
    void PreviewRoomEvent(){
        if(alienTouched||room.held!=null)return;
        room.hasVisitor=HasAlien;
        room.StartRoomEvent(true);
        if(SpaceMap&&HasAlien)
            room.skyEvent=(RoomLife.SkyEvent)(1+skyPreview++%4);
    }
#endif
    static int ParcelDay(System.DateTime utc){
        var date=utc.AddHours(9);
        return date.Year*10000+date.Month*100+date.Day;
    }
    bool ParcelPreview{
        get{
#if UNITY_EDITOR
            if(editorMap.HasValue||previewAllHamsters)return true;
#endif
            return room.previewEvent||Practice;
        }
    }
    void OpenSpaceParcel(){
        parcelPaid=false;
        if(!HasAlien||ParcelPreview)return;
        int day=ParcelDay(System.DateTime.UtcNow);
        if(PlayerPrefs.GetInt(ParcelDayKey)>=day)return;
        PlayerPrefs.SetInt(ParcelDayKey,day);
        GiveCookies(ParcelReward);
        parcelPaid=true;
        Sound("Seed",.38f);
    }
    void DrawSkyGuests(){
        float t=8-room.eventTime,fade=Mathf.SmoothStep(0,1,Mathf.Min(t,room.eventTime));
        float rise=Mathf.SmoothStep(0,1,(Mathf.Min(t,room.eventTime)-.8f)/1.45f);
        float x=alienPos.x,y=RoomTop+alienPos.y;
        string line;
        switch(room.skyEvent){
            case RoomLife.SkyEvent.Guests:
                line=t<3?L("어?! 우리 별 친구들이야!","My friends from home!","あっ！ぼくの星の友だちだ！"):
                    L("지구인! 내 친구들을 소개할게!","Earthling, meet my friends!","地球人！友だちを紹介するね！");
                for(int i=0;i<3;i++){
                    float u=Mathf.SmoothStep(0,1,(Mathf.Min(t,room.eventTime)-1.5f-i*.22f)/1.1f);
                    if(u<=0)continue;
                    float gx=Mathf.Lerp(225,91+i*134+21*Mathf.Sin(t*3+i),u);
                    float gy=RoomTop+Mathf.Lerp(111,207+i%2*102+16*Mathf.Sin(t*5+i),u);
                    float r=28*u;
                    GUI.DrawTexture(new Rect(gx-r,gy-r,r*2,r*2),spaceGuests[i]);
                    if(u>.95f)RoomHeart(gx+21,gy-20,Mathf.Repeat(t+i*.34f,1.6f));
                }
                break;
            case RoomLife.SkyEvent.Meteors:
                line=L("별똥별이다! 얼른 소원 빌어!","Quick, make a wish!","流れ星だ！お願いしよう！");
                y-=Mathf.Abs(Mathf.Sin(t*5))*38*fade;
                break;
            case RoomLife.SkyEvent.Gravity:
                line=L("지구인, 우리 같이 날자!","Fly with me, Earthling!","地球人、一緒に飛ぼう！");
                x+=25*Mathf.Sin(t*2)*rise;y-=Mathf.Min(76,alienPos.y-35)*rise;
                break;
            default:
                line=t<3?L("고향에서 택배가 왔어!","A parcel from home!","故郷からお届け物だ！"):
                    ParcelPreview?L("우주 택배 미리보기","Parcel preview","宇宙便のプレビュー"):
                    parcelPaid?L("햄찌쿠키 +","Cookies +","クッキー +")+ParcelReward:
                    L("오늘 선물은 받았어. 내일 또 만나!","Gift claimed. See you tomorrow!","今日は受け取ったよ。また明日！");
                float py=RoomTop+Mathf.Lerp(-50,235,Mathf.SmoothStep(0,1,t/2.8f))+6*Mathf.Sin(t*3);
                if(t<3)BalloonGift(225,py,1.45f*fade);
                else{
                    CookieIcon(225,py,35*fade);
                    for(int i=0;i<8;i++)Glint(225+55*Mathf.Cos(t+i*.7854f),py+55*Mathf.Sin(t+i*.7854f),7*fade);
                }
                break;
        }
        AlienArt(x,y+4*Mathf.Sin(t*4),25,true);
        if(t<.3f||room.eventTime<.4f)return;
        Box(64,RoomTop+491,322,67,PanelColor,22);
        Label(74,RoomTop+494,302,27,alienName,14,AccentColor);
        Label(74,RoomTop+519,302,34,line,17,InkColor);
    }
    void SpaceVisit(){
        float t=8-room.eventTime;
        float ease=Mathf.SmoothStep(0,1,Mathf.Min(t,room.eventTime)/1.7f);
        float x=Mathf.Lerp(t<4?363:87,225,ease),y=RoomTop+62+ease*38+6*Mathf.Sin(t*4);
        Box(0,RoomTop,450,600,0x1d124c,0,.53f*ease);
        if(room.skyEvent==RoomLife.SkyEvent.Meteors){
            for(int i=0;i<15;i++){
                float u=Mathf.Repeat(t*(.32f+i%3*.09f)+i*.618f,1);
                float sx=40+(i*137)%550-205*u,sy=RoomTop+12+u*354;
                float alpha=ease*Mathf.Sin(u*Mathf.PI);
                for(int j=1;j<10;j++)Box(sx+j*3,sy-j*5,5,6,0xffe6a6,3,alpha*(1-j*.1f));
                Glint(sx,sy,(8+i%4)*alpha);
            }
            return;
        }
        if(room.skyEvent==RoomLife.SkyEvent.Gravity||room.skyEvent==RoomLife.SkyEvent.Parcel)return;
        var saved=GUI.color;
        GUI.color=new Color(1,1,1,ease);
        for(int j=0;j<24;j++){
            float w=80+j*12;
            Box(x-w/2,y+22+j*16,w,16,0x79ffff,0,.23f*ease*(1-j/24f));
        }
        Box(x-34,y-44,68,62,0xa4fbff,31);
        Box(x-28,y-38,56,53,0x4877ae,26);
        if(room.skyEvent==RoomLife.SkyEvent.Guests){
            if(Mathf.Min(t,room.eventTime)<1.8f)GUI.DrawTexture(new Rect(x-20,y-34,40,40),spaceGuests[0]);
        }else AlienArt(x,y-14,20,t>3&&t<4);
        Box(x-57,y+3,114,22,0x7567cb,11);
        Box(x-67,y-3,134,19,0xe4dfff,9);
        for(int j=-2;j<=2;j++)Box(x+j*23-5,y+1,10,10,Mathf.Sin(t*7+j)>0?0xff9cadu:0xffdc61u,5);
        GUI.color=saved;
    }
    bool DrawSpacePose(RoomLife.Pet p){
        float x=p.x,y=RoomTop+p.y-p.lift,r=p.radius;
        if(room.eventTime>0){
            float t=8-room.eventTime;
            float lift=Mathf.SmoothStep(0,1,(Mathf.Min(t,room.eventTime)-1)/1.5f);
            if(room.skyEvent==RoomLife.SkyEvent.Gravity){
                x+=lift*30*Mathf.Sin(t*1.8f+p.id);
                y=RoomTop+p.y-lift*Mathf.Min(p.y-43,98+29*Mathf.Sin(t*2+p.id));
            }else if(room.skyEvent==RoomLife.SkyEvent.Meteors){
                x+=lift*24*Mathf.Sin(t*3+p.id);
                y-=lift*34*Mathf.Abs(Mathf.Sin(t*5+p.id));
            }else if(room.skyEvent==RoomLife.SkyEvent.FirstVisit)
                y=RoomTop+p.y-lift*(47+12*Mathf.Sin(t*4+p.id));
            else y-=lift*12*Mathf.Abs(Mathf.Sin(t*4+p.id));
            Pic(p.id,x,y,r,12*Mathf.Sin(t*3+p.id),Bowl.Ball.Face.Happy);
            Glint(x+r*.7f,y-r,8*lift);
            return true;
        }
        switch(p.activity){
            case RoomLife.Activity.Launch:
                Glint(x,y+54,14+5*Mathf.Sin(p.phase*21));
                GUI.DrawTexture(new Rect(x-37,y-42,74,93),spaceRocket);
                Pic(p.id,x,y,17,0,Bowl.Ball.Face.Happy);
                break;
            case RoomLife.Activity.Moon:
                Pic(p.id,x,y,r,-12,Bowl.Ball.Face.Blink);
                Label(x+16,y-39,42,22,"Zzz",15,white);break;
            case RoomLife.Activity.Float:
            case RoomLife.Activity.Orbit:
                Pic(p.id,x,y,r,p.activity==RoomLife.Activity.Float?(6-p.wait)*120:18*Mathf.Sin(p.phase*4),Bowl.Ball.Face.Happy);
                Glint(x-r,y+9,7);break;
            default:
                if(p.blossom<=0)return false;
                Pic(p.id,x,y,r,0,Bowl.Ball.Face.Happy);
                Glint(x+r*.55f,y-r,12);break;
        }
        return true;
    }
}
