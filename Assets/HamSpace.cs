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
    void SpaceVisit(){
        float t=8-room.eventTime;
        float ease=Mathf.SmoothStep(0,1,Mathf.Min(t,room.eventTime)/1.7f);
        float x=Mathf.Lerp(t<4?363:87,225,ease),y=RoomTop+62+ease*38+6*Mathf.Sin(t*4);
        Box(0,RoomTop,450,600,0x1d124c,0,.53f*ease);
        var saved=GUI.color;
        GUI.color=new Color(1,1,1,ease);
        for(int j=0;j<24;j++){
            float w=80+j*12;
            Box(x-w/2,y+22+j*16,w,16,0x79ffff,0,.23f*ease*(1-j/24f));
        }
        Box(x-34,y-44,68,62,0xa4fbff,31);
        Box(x-28,y-38,56,53,0x4877ae,26);
        Box(x-19,y-26,38,31,0x99ffa1,15);
        for(int s=-1;s<=1;s+=2){
            Box(x+s*9-3,y-17,6,9,0x392856,3);
            Box(x+s*14-4,y-7,8,4,0xff95ba,2);
        }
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
            y=RoomTop+p.y-lift*(47+12*Mathf.Sin(t*4+p.id));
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
