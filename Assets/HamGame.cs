using UnityEngine;
using System.Collections.Generic;

public class HamGame:MonoBehaviour {
    Bowl game;
    Texture2D[] art=new Texture2D[11];
    Font font;
    int current,next,best,count;
    float x=225,scale,left,top,clock;
    bool paused,aim;
    Vector2 pointer;
    struct Pop {public float x,y,time;public string text;}
    List<Pop> pops=new List<Pop>();
    void Start(){
        Application.targetFrameRate=60;
        for(int i=0;i<11;i++)art[i]=Resources.Load<Texture2D>("h"+i);
        font=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","Apple SD Gothic Neo","Noto Sans CJK KR","Arial"},30);
        best=PlayerPrefs.GetInt("best.v2");
        ResetGame();
    }
    void ResetGame(){
        game=new Bowl();
        game.Grow=(a,p)=>{
            best=Mathf.Max(game.score,best);
            PlayerPrefs.SetInt("best.v2",best);
            pops.Add(new Pop{x=a.x,y=a.y-a.R,time=Time.time,text=(game.combo>1?game.combo+"연쇄  ":"")+"+"+p});
        };
        current=next=count=0;x=225;paused=aim=false;pops.Clear();
    }
    void OnApplicationPause(bool sleep){
        if(sleep&&game!=null){paused=true;aim=false;PlayerPrefs.Save();}
    }
    void Update(){
        var area=Screen.safeArea;
        scale=Mathf.Min(area.width/450,area.height/800);
        if(scale<=0)return;
        left=area.center.x-225*scale;top=Screen.height-area.center.y-400*scale;
        if(!paused&&!game.Over){
            clock+=Mathf.Min(.08f,Time.deltaTime);
            while(clock>=1f/120){game.Step();clock-=1f/120;}
        }
        pops.RemoveAll(p=>Time.time-p.time>.8f);
        pointer=new Vector2((Input.mousePosition.x-left)/scale,(Screen.height-Input.mousePosition.y-top)/scale);
        if(Input.GetMouseButtonDown(0)){
            if(paused||game.Over){
                if(new Rect(100,394,250,60).Contains(pointer)){
                    if(game.Over)ResetGame();else paused=false;
                }else if(new Rect(100,464,250,54).Contains(pointer))ResetGame();
                return;
            }
            if(pointer.y<116&&pointer.x>363){paused=true;return;}
            aim=pointer.y>118&&pointer.y<710&&game.cooldown<=0;
        }
        if(!aim||paused||game.Over)return;
        x=Bowl.Clamp(pointer.x,Bowl.Size[current]);
        if(Input.GetMouseButtonUp(0)){
            game.Drop(current,x);aim=false;current=next;
            count++;
            // 12 is divisible by every possible number of eligible levels (1..4).
            next=count==1 ? 1 : game.PickDrop(Random.Range(0,100),Random.Range(0,100),Random.Range(0,12),current);
            x=Bowl.Clamp(x,Bowl.Size[current]);
        }
    }
    static Color C(uint rgb,float alpha=1)=>new Color((rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f,alpha);
    const uint brown=0x633b32,white=0xfff9ec,berry=0xd85b51;
    void Box(float x,float y,float w,float h,uint c,float radius=0,float opacity=1){
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,C(c,opacity),0,radius);
    }
    void Label(float x,float y,float w,float h,string s,int size,uint col=brown){
        var style=new GUIStyle{font=font,fontStyle=FontStyle.Bold,fontSize=size,alignment=TextAnchor.MiddleCenter};
        style.normal.textColor=C(col);
        GUI.Label(new Rect(x,y,w,h),s,style);
    }
    void Pic(int n,float cx,float cy,float r,float angle=0){
        var old=GUI.matrix;
        if(angle!=0){
            // Rotate in board coordinates before applying the viewport scale and offset.
            var pivot=new Vector3(cx,cy,0);
            GUI.matrix=old*Matrix4x4.TRS(pivot,Quaternion.Euler(0,0,angle),Vector3.one)
                *Matrix4x4.Translate(-pivot);
        }
        r*=n==10?1.32f:1.1f;
        GUI.DrawTexture(new Rect(cx-r,cy-r,2*r,2*r),art[n]);
        GUI.matrix=old;
    }
    void OnGUI(){
        if(Event.current.type!=EventType.Repaint||scale<=0)return;
        Box(0,0,Screen.width,Screen.height,0xffdba4);
        GUI.matrix=Matrix4x4.TRS(new Vector3(left,top),Quaternion.identity,new Vector3(scale,scale,1));
        for(int i=-600;i<1200;i+=44){
            Box(i,-600,22,2000,white,0,.23f);Box(-600,i,1800,22,white,0,.23f);
        }
        Label(16,4,418,49,"햄찌가 한가득",28);
        Box(20,58,337,56,0xe39f66,21);Box(20,54,337,56,white,21);
        Label(26,57,106,20,"점수",13,berry);Label(26,74,106,32,game.score.ToString("N0"),22);
        Label(134,57,102,20,"최고 기록",13,berry);Label(134,74,102,32,best.ToString("N0"),21);
        Label(238,58,62,46,"다음",15);Pic(next,321,82,20);
        Box(373,59,56,56,0xad6242,22);Box(373,54,56,56,0xde7953,22);
        Box(391,71,7,22,white,3);Box(404,71,7,22,white,3);
        Box(15,131,420,574,0xbe7149,30);Box(15,126,420,574,0xeb995d,30);
        Box(24,135,402,555,0xfff6dc,22);
        for(int i=0;i<10;i++){
            Box(26+i*40,653+(i%3)*7,39,24,0xfce6bb,12);
        }
        for(int i=30;i<420;i+=20)Box(i,231,11,3,game.danger>0?berry:0xe8af87,1);
        if(game.danger>0)Box(25,230,400*game.danger/1.6f,5,berry,2);
        if(game.balls.Count==0){
            Pic(0,154,391,27,-12);Label(185,367,30,48,"+",24);
            Pic(0,246,391,27,12);Label(278,367,28,48,"›",27);Pic(1,340,391,35);
            Label(25,445,400,34,"좌우로 움직이고 놓아 봐!",20);
            Label(25,481,400,28,"같은 햄찌끼리 만나면 한 단계 성장해요",15,0xa56b4a);
        }
        foreach(var a in game.balls)Pic(a.level,a.x,a.y,a.R*(1+.08f*Mathf.Sin(Mathf.Min(1,a.age*5)*Mathf.PI)),a.angle);
        if(game.cooldown<=0&&!game.Over){
            float end=690;
            foreach(var a in game.balls){
                float dx=x-a.x,r=a.R+Bowl.Size[current];
                if(Mathf.Abs(dx)<r)end=Mathf.Min(end,a.y-Mathf.Sqrt(r*r-dx*dx));
            }
            for(float y=206;y<end&&(aim||game.balls.Count>0);y+=15)Box(x-2,y,4,6,0xd49165,2);
            Pic(current,x,170,Bowl.Size[current]);
        }
        foreach(var p in pops)Label(Mathf.Clamp(p.x,70,380)-70,p.y-30-(Time.time-p.time)*57,140,32,p.text,21,berry);
        Box(16,718,418,68,white,23);
        if(count==0){
            Pic(10,74,752,18);Label(97,718,310,68,"씨앗을 먹으면 한 단계 커져요!",17);
        }else for(int i=0;i<10;i++)Pic(i,44+i*40,751,12+i*.85f);
        if(!paused&&!game.Over)return;
        Box(-600,-600,1800,2000,brown,0,.52f);
        Box(55,265,340,270,white,30);
        Label(55,285,340,52,game.Over?"사육장이 꽉 찼어!":"잠깐 쉬는 중",26);
        Label(55,341,340,35,game.score.ToString("N0")+" 점",22);
        Box(100,394,250,60,berry,22);
        Label(100,394,250,60,game.Over?"한 번 더":"계속하기",20,white);
        if(!game.Over)Label(100,464,250,54,"처음부터",17);
        else Label(100,464,250,54,"최고 기록  "+best,17);
    }
}
