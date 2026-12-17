using UnityEngine;

public partial class HamGame {
    Texture2D whale;
    static Vector2 SeaFish(float time,int i,bool inRoom){
        bool right=i<2;
        float x=Mathf.Repeat(time*(right?31:23)+i*54,640)-90;
        return new Vector2(right?x:450-x,(inRoom?46+i*20:48+i*14)+7*Mathf.Sin(time*2+i)+10);
    }
    static Vector2 JellyCenter(float time,int i,bool inRoom){
        float phase=time*1.45f+i*3;
        return new Vector2((i==0?44:404)+10*Mathf.Sin(phase*.43f),
            (inRoom?72+i*17:200+i*230)+15*Mathf.Sin(phase*.6f));
    }
    void OceanTap(float x,float y){
        for(int i=0;i<4;i++){
            var offset=new Vector2(x,y)-SeaFish(room.seaTime,i,true);
            if(Mathf.Abs(offset.x)<21&&Mathf.Abs(offset.y)<14){
                room.SeaTap(Mathf.Clamp(x,100,350),60);return;
            }
        }
        for(int i=0;i<2;i++){
            if(Vector2.Distance(new Vector2(x,y),JellyCenter(room.seaTime,i,true))<32){
                room.SeaTap(i==0?44:404,72);return;
            }
        }
        room.SeaTap(x,y);
    }
    void Pearl(float x,float y,float r){
        Box(x-r,y-r,r*2,r*2,0xabbdfc,r);
        Box(x-r,y-r,r*1.85f,r*1.8f,0xfff6ed,r*.9f);
        Box(x-r*.7f,y-r*.8f,r*.82f,r*.82f,white,r*.41f);
        Glint(x+r*.75f,y-r*.7f,r*.62f);
    }
    void WhaleVisit(){
        float t=8-room.eventTime;
        float fade=Mathf.Clamp01(Mathf.Min(t,room.eventTime)*1.4f);
        Box(0,RoomTop,450,600,0x07154f,0,.74f*fade);
        for(int i=0;i<25;i++){
            float x=22+i*127%401+9*Mathf.Sin(t+i);
            float y=RoomTop+Mathf.Repeat(i*77-t*34,541)+25;
            Glint(x,y,fade*(3+3*Mathf.Sin(t*3+i)));
        }
        float leftX=450-95*t,cy=RoomTop+88+13*Mathf.Sin(t*1.8f);
        float leftEdge=Mathf.Max(0,leftX),rightEdge=Mathf.Min(450,leftX+310);
        if(rightEdge<=leftEdge)return;
        float w=rightEdge-leftEdge;
        var rect=new Rect(leftEdge,cy-77.5f,w,155);
        var uv=new Rect((leftEdge-leftX)/310,0,w/310,1);
        var old=GUI.color;
        GUI.color=new Color(.4f,1,1,.19f);
        for(int i=-2;i<=2;i+=4)
            GUI.DrawTextureWithTexCoords(new Rect(rect.x,rect.y+i*3,w,155),whale,uv);
        GUI.color=old;
        GUI.DrawTextureWithTexCoords(rect,whale,uv);
        for(int i=0;i<7;i++){
            float x=leftX+91+14*i;
            if(x>10&&x<440)Glint(x,cy-24+i*4,4+4*Mathf.Cos(t*5+i));
        }
    }
    bool DrawSeaPose(RoomLife.Pet p){
        float x=p.x,y=RoomTop+p.y-p.lift,r=p.radius,t=room.seaTime;
        if(room.eventTime>0){
            float u=8-room.eventTime;
            if(u<5.7f&&roomWalk)
                GUI.DrawTextureWithTexCoords(new Rect(x-r*1.1f,y-r*1.1f-4*Mathf.Sin(u*3+p.id),r*2.2f,r*2.2f),
                    roomWalk,new Rect(648/1280f,((10-p.id)*160+8)/1760f,144/1280f,144/1760f));
            else{
                Pic(p.id,x,y-10*Mathf.Abs(Mathf.Sin(u*4+p.id)),r,0,Bowl.Ball.Face.Happy);
                RoomHeart(x+r*.6f,y-r-10,Mathf.Min(1,room.eventTime));
            }
            return true;
        }
        var face=p.smile>0?Bowl.Ball.Face.Happy:p.body.Eyes;
        switch(p.activity){
            case RoomLife.Activity.Crown:
                Pic(p.id,x,y,r,0,face);
                for(int i=-2;i<=2;i++)Pearl(x+8*i,y-r+Mathf.Abs(i)*4,5+(i==0?3:0));
                Glint(x,y-r-10,6+3*Mathf.Sin(4*t));break;
            case RoomLife.Activity.Shell:
                Pic(p.id,x,y+2*Mathf.Sin(3*t),r*.82f,0,Bowl.Ball.Face.Blink);
                Box(x-26,y+9,52,12,0xffb6ab,6);
                Label(x+7,y-54,45,28,"Zzz",16,InkColor);break;
            case RoomLife.Activity.Float:
                Pic(p.id,x,y,r,9*Mathf.Sin(3*t),face);
                GUI.DrawTexture(new Rect(x-r-10,y-r-10,2*r+20,2*r+20),bubble);
                break;
            case RoomLife.Activity.Dance:
                float dx=x<225?48:-48;
                GUI.DrawTexture(new Rect(x+dx-22,y-33+9*Mathf.Sin(t*5),44,48),jelly);
                Pic(p.id,x,y,r,15*Mathf.Sin(t*5),Bowl.Ball.Face.Happy);break;
            case RoomLife.Activity.Fish:
                Pic(p.id,x,y,r,0,face);
                for(int i=0;i<4;i++){
                    float a=t*2+i*Mathf.PI/2;
                    GUI.DrawTextureWithTexCoords(new Rect(x+54*Mathf.Cos(a)-16,y+37*Mathf.Sin(a)-9,32,18),fish,
                        Mathf.Sin(a)<0?new Rect(0,0,1,1):new Rect(1,0,-1,1));
                }
                break;
            default:
                if(p.blossom<=0)return false;
                Pic(p.id,x,y,r,0,face);Pearl(x+r*.58f,y-r*.8f,9);break;
        }
        return true;
    }
}
