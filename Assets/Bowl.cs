using System;
using System.Collections.Generic;

public class Bowl {
    public const float Tick=1f/120;
    public static readonly int[] Size={17,22,28,35,43,52,62,73,85,98,11};
    public const int Seed=10;
    public const int SeedRollCount=500;
    public int AssistPercent => score<30 ? 70 : score<100 ? 45 : score<250 ? 20 : 0;
    int rollSide=1;

    // Roll for the seed first so assistance never affects its rarity.
    public int PickDrop(int seedRoll,int assistRoll,int choice,int current){
        if(seedRoll==0)return Seed;
        if(assistRoll>=AssistPercent)return choice%4;
        int mask=0;
        foreach(var a in balls){
            if(a.level>=4 || a.age<.4f)continue;
            bool covered=false;
            foreach(var b in balls){
                if(b.y<a.y && b.age>=.4f && Math.Abs(b.x-a.x)<a.R+b.R){
                    covered=true;
                    break;
                }
            }
            if(!covered)mask|=1<<a.level;
        }
        if(mask==0)return current<4 ? current : choice%4;
        int count=0;
        for(int i=0;i<4;i++)if((mask&(1<<i))!=0)count++;
        int index=choice%count;
        for(int i=0;i<4;i++)if((mask&(1<<i))!=0 && index--==0)return i;
        return choice%4;
    }
    public class Ball {
        public enum Face {Open,Half,Blink,Happy}
        static readonly Random expressions=new Random();
        float nextBlink;
        bool landed,grew;
        public Face Eyes {
            get {
                if(level==Seed)return Face.Open;
                if(grew && age<.65f)return Face.Happy;
                if(!landed || age<nextBlink)return Face.Open;
                float t=age-nextBlink;
                return t<.045f || t>.145f ? Face.Half : Face.Blink;
            }
        }
        public void Land(){
            if(landed || level==Seed)return;
            landed=true;
            nextBlink=age+.8f+1.6f*(float)expressions.NextDouble();
        }
        public void Animate(){
            if(landed && age>=nextBlink+.19f)
                nextBlink=age+2f+3f*(float)expressions.NextDouble();
        }
        public void Celebrate(){age=0;grew=true;landed=false;Snapshot(true);}
        public float prevX,prevY,prevAngle,visualX;
        public void Snapshot(bool reset=false){
            if(reset)visualX=x;
            prevX=visualX;prevY=y;prevAngle=angle;
        }
        public float x,y,vx,vy,age,angle;
        public int level;
        public float R => Size[level];
        public Ball(int k,float px,float py){level=k;x=px;y=py;Snapshot(true);}
    }
    public List<Ball> balls=new List<Ball>();
    public int score,combo;
    public float danger,cooldown;
    public bool Over => danger>=1.6f;
    public Action<Ball,int> Grow;
    public void Drop(int level,float x){
        if(Over||cooldown>0)return;
        balls.Add(new Ball(level,x,170));
        cooldown=.48f;
        combo=0;
    }
    public static float Clamp(float x,float r)=>Math.Max(25+r,Math.Min(425-r,x));
    void Bound(Ball a){
        float safe=Clamp(a.x,a.R);
        if(safe!=a.x){
            if((a.x-safe)*a.vx>0)a.vx*=-.23f;
            a.x=safe;
        }
        if(a.y>690-a.R){
            a.Land();
            a.y=690-a.R;
            if(a.vy>0)a.vy=a.vy>70?-a.vy*.19f:0;
        }
    }
    public void Step(){
        const float dt=Tick;
        if(Over)return;
        cooldown-=dt;
        foreach(var a in balls){
            a.Snapshot();
            a.age+=dt;a.Animate();a.vy+=1250*dt;a.vx*=.994f;
            a.y+=a.vy*dt;a.x+=a.vx*dt;
            Bound(a);
        }
        for(int pass=0;pass<6;pass++)
        for(int i=0;i<balls.Count;i++){
            var a=balls[i];
            for(int j=i+1;j<balls.Count;j++){
                var b=balls[j];
                float dx=b.x-a.x,dy=b.y-a.y,total=a.R+b.R;
                float sq=dx*dx+dy*dy;
                if(sq>total*total)continue;
                bool seed=(a.level==Seed)^(b.level==Seed);
                if(seed||(a.level==b.level&&a.level<9)){
                    if(seed){
                        if(a.level==Seed){balls[i]=a=b;}
                    }else{
                        a.x+=dx/2;a.y+=dy/2;
                        a.vx=(a.vx+b.vx)*.5f;
                    }
                    balls.RemoveAt(j--);
                    a.level=Math.Min(9,a.level+1);
                    a.vy=-65;a.vx*=.35f;
                    Bound(a);
                    a.Celebrate();
                    int points=a.level*(a.level+1)/2+Math.Min(combo,3);
                    combo++;
                    score+=points;
                    Grow?.Invoke(a,points);
                    continue;
                }
                if(sq<.0001f){dy=-.01f;dx=0;sq=.0001f;}
                float d=(float)Math.Sqrt(sq);
                dx/=d;dy/=d;
                if(dy>.45f)a.Land();
                if(dy<-.45f)b.Land();
                float wa=b.R*b.R/(a.R*a.R+b.R*b.R),wb=1-wa;
                float p=total-d;
                a.x-=dx*p*wa;a.y-=dy*p*wa;
                b.x+=dx*p*wb;b.y+=dy*p*wb;
                float v=(a.vx-b.vx)*dx+(a.vy-b.vy)*dy;
                if(v>0){
                    // A soft, off-centre landing breaks the symmetry of a vertical stack.
                    // Apply opposite impulses, weighted by mass, only on fast impacts.
                    if(v>130 && Math.Abs(dx)<.18f){
                        int side=Math.Abs(dx)>.005f ? Math.Sign(dx) :
                            (dy<0 ? rollSide : -rollSide);
                        rollSide=-rollSide;
                        float slide=side*Math.Min(115f,v*.17f)*(1-Math.Abs(dx)/.18f);
                        a.vx-=slide*wa;
                        b.vx+=slide*wb;
                    }
                    v*=v>90?1.21f:1;
                    a.vx-=dx*v*wa;a.vy-=dy*v*wa;
                    b.vx+=dx*v*wb;b.vy+=dy*v*wb;
                }
                Bound(b);
            }
            Bound(a);
        }
        bool high=false;
        foreach(var a in balls){
            // Friction applies once per tick, independent of contact count.
            if(a.y>=690-a.R-.01f && a.vy==0)a.vx*=.955f;
            // Ease horizontal contact corrections without changing the collision geometry.
            float lag=Math.Min(4f,a.R*.15f);
            a.visualX=a.x-Math.Max(-lag,Math.Min(lag,(a.x-a.prevX)*.62f));
            a.angle=Math.Max(-38,Math.Min(38,a.angle*.978f+(a.visualX-a.prevX)*38/a.R));
            if(a.age>.85f&&a.y-a.R<232)high=true;
        }
        danger=high?danger+dt:0;
    }
}
