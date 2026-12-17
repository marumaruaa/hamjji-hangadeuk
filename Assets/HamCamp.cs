using UnityEngine;

public partial class HamGame {
    Vector2 Firefly(int i){
        if(i==0&&room.glowTime>0){
            float u=Mathf.Clamp01((4-room.glowTime)*.75f);
            return new Vector2(Mathf.Lerp(room.glowX,Mathf.Clamp(room.glowX,89,361),u)+u*27*Mathf.Sin(room.campTime*5),
                Mathf.Lerp(room.glowY,Mathf.Clamp(room.glowY,280,520)-44,u)+u*8*Mathf.Cos(room.campTime*7));
        }
        float t=room.campTime*.83f+i*2;
        return new Vector2(48+i*69+24*Mathf.Sin(t),289+i*47%215+20*Mathf.Cos(t*1.4f));
    }
    bool CampTap(float x,float y){
        if(x>301&&x<358&&y>190&&y<262)room.ToggleLantern();
        else if(y<120&&(x<175||x>300))room.DropNut(x);
        else{
            for(int i=0;i<6;i++)if(Vector2.Distance(new Vector2(x,y),Firefly(i))<26){
                room.Chase(x,y);Sound("Tap");return true;
            }
            return false;
        }
        Sound("Tap");return true;
    }
    void DrawCampSite(){
        float y=RoomTop+231;
        Box(21,y+6,123,26,0x22213f,13,.65f);
        Box(19,y,124,26,0x754038,12);
        Box(23,y,109,17,0xbd7451,8);
        Box(31,y+4,80,3,0xebaa71,1.5f);
        Box(37,y+14,39,2,0x954536,1);
        Box(118,y,26,26,0xf8c485,13);
        Box(123,y+5,16,16,0xb96541,8);
        Box(126,y+8,10,10,0xffcd93,5);
        // Pine boughs mark the two tappable edges of the forest.
        for(int side=0;side<2;side++){
            float x=side==0?21:428;
            for(int j=0;j<3;j++)for(int k=0;k<6;k++){
                float w=4+j*3+k*3;
                Box(x-w,RoomTop+49+j*15+k*4,2*w,7,j==0?0x527677u:j==1?0x38616bu:0x294e62u,3);
            }
            Acorn(x,RoomTop+98,6);
        }
        if(room.lightsOff)Box(0,RoomTop,450,600,0x07092b,0,.46f);
        y=RoomTop+225;
        if(!room.lightsOff)for(int i=1;i<=4;i++)Box(330-i*13,y-i*13,i*26,i*26,0xffb948,i*13,.1f);
        Box(321,y-27,18,20,0x362b43,9);Box(324,y-24,12,14,0x84748a,6);
        Box(316,y-15,28,34,0x452735,6);
        Box(319,y-10,22,23,room.lightsOff?0x667693u:0xffcc50u,5);
        Box(324,y-6,12,17,room.lightsOff?0x8996aau:0xfff9c9u,6);
        Box(313,y-17,34,7,0xd66140,3);Box(313,y+14,34,7,0xd66140,3);
        if(room.nutTime>0){
            float u=Mathf.Clamp01((3.8f-room.nutTime)*1.3f);
            Acorn(Mathf.Lerp(room.nutX<225?21:428,room.nutX,u),RoomTop+98+204*u*u,9);
        }
        if(room.eventTime>0)DrawMeteors();
    }
    void DrawFireflies(){
        for(int i=0;i<6;i++){
            var f=Firefly(i);float y=f.y+RoomTop;
            float pulse=.7f+.3f*Mathf.Sin(room.campTime*4+i);
            Box(f.x-11,y-11,22,22,0xebff70,11,.23f*pulse);
            Box(f.x-6,y-6,12,12,0xe2ff53,6,.55f*pulse);
            Box(f.x-3,y-3,6,6,0xffffbd,3);
        }
    }
    void DrawMeteors(){
        float t=8-room.eventTime;
        Box(0,RoomTop,450,600,0x090725,0,.54f*Mathf.Clamp01(Mathf.Min(t,room.eventTime)*1.5f));
        var old=GUI.matrix;
        for(int i=0;i<11;i++){
            bool last=i==10;
            float u=(t-(last?5.8f:.55f+i*.45f))/(last?1.65f:1.05f);
            if(u<0||u>1)continue;
            float x=last?454-449*u:150+i*101%334-191*u;
            float y=RoomTop+(last?6+147*u:7+i*17%63+73*u);
            float a=Mathf.Sin(u*Mathf.PI);
            GUI.matrix=old*Matrix4x4.TRS(new Vector3(x,y),Quaternion.Euler(0,0,last?-18:-21),Vector3.one);
            for(int j=0;j<15;j++){
                float h=(last?4:2)*(1-j/16f);
                Box(j*(last?8:4),-h,last?9:5,h*2,last?0xffdf85u:0xaeeaffu,h,a*(1-j/15f));
            }
            Glint(0,0,(last?19:8)*a);
            GUI.matrix=old;
        }
    }
    void Acorn(float x,float y,float r){
        Box(x-r,y-r,2*r,2.3f*r,0xf1a052,r);
        Box(x-r-1,y-r,2*r+2,r,0x854537,r*.45f);
        Box(x-1,y-r-3,3,5,0xad7547,1);
        Box(x-r*.5f,y+1,3,4,0xffdf98,1);
    }
    void Marshmallow(float x,float y,uint color){
        Box(x-10,y-9,20,18,0x663746,5);
        Box(x-9,y-8,18,15,color,4);
        Box(x-7,y-6,12,3,white,1,.5f);
    }
    bool DrawCampPose(RoomLife.Pet p){
        float x=p.x,y=RoomTop+p.y-p.lift,r=p.radius;
        if(room.eventTime>0){
            if(room.eventTime>5.2f){
                GUI.DrawTextureWithTexCoords(new Rect(x-r*1.1f,y-r*1.1f,r*2.2f,r*2.2f),
                    roomWalk,new Rect(648/1280f,((10-p.id)*160+8)/1760f,144/1280f,144/1760f));
            }else{
                Pic(p.id,x,y-3,r,0,room.eventTime<1.5f?Bowl.Ball.Face.Happy:Bowl.Ball.Face.Blink);
                for(int s=-1;s<=1;s+=2){
                    Box(x+s*5-6,y+4,12,14,0x874743,6);
                    Box(x+s*5-5,y+5,10,11,0xffddbe,5);
                }
                Glint(x+r*.75f,y-r,5+3*Mathf.Sin(room.campTime*6+p.id));
            }
        }else if(room.surprise>0){
            Pic(p.id,x,y-12*Mathf.Sin(Mathf.PI*room.surprise/.9f),r);
            Label(x+12,y-r-26,24,30,"!",21,0xffdf75);
        }else if(p.activity==RoomLife.Activity.Tent){
            Pic(p.id,x,y+2*Mathf.Sin(room.campTime*3),r*.84f,0,Bowl.Ball.Face.Blink);
            Box(x-r*.8f,y+7,r*1.6f,14,0x9771b3,7);
            Box(x-r*.8f,y+6,r*1.6f,5,0xffd0ac,2);
            Label(x+7,y-48+4*Mathf.Sin(room.campTime*3),46,24,"Zzz",15,white);
        }else if(p.burnt&&p.wait<=1.65f){
            Pic(p.id,x,y,r,0,Bowl.Ball.Face.Cry);CampProps(p,y);
        }else return false;
        return true;
    }
    void CampProps(RoomLife.Pet p,float y){
        float x=p.x;
        if(p.activity==RoomLife.Activity.Roast){
            float dir=x<226?1:-1;
            float u=Mathf.Clamp01((p.wait-1.25f)*2);
            float mx=x+dir*(12+35*u),my=y+9-42*u+3*Mathf.Sin(p.phase*4);
            var old=GUI.matrix;
            Vector2 d=new Vector2(mx-x,my-y-12);
            GUI.matrix=old*Matrix4x4.TRS(new Vector3(x,y+12),Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg),Vector3.one);
            Box(0,-2,d.magnitude,4,0xf4af68,2);GUI.matrix=old;
            Marshmallow(mx,my,p.wait>2.6f?0xfff5e2u:p.burnt&&p.wait<1.65f?0x48303bu:0xeea75bu);
        }else if(p.activity==RoomLife.Activity.Log){
            for(int i=-1;i<=1;i+=2){
                float fy=y+p.radius*.65f+i*4*Mathf.Sin(p.phase*6);
                Box(x+i*9-6,fy,12,12,0x7f4141,6);Box(x+i*9-5,fy+1,10,9,0xffcfac,5);
            }
        }else if(p.activity==RoomLife.Activity.Nut&&p.wait>.6f)Acorn(x,y+9,7);
        else if(p.activity==RoomLife.Activity.Friend&&p==room.receiver&&room.gift<=0)Marshmallow(x,y+10,0xffefd4);
    }
}
