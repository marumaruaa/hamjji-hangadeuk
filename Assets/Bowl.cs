using System;
using System.Collections.Generic;

public class Bowl {
    public const float Tick=1f/120;
    public const int MaxLevel=10; // Zero-based, 11 hamster stages
    public const int Seed=MaxLevel+1;
    public static readonly int[] Size={17,22,28,35,43,52,62,73,85,98,113,11};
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
                if(b.y<a.y && b.age>=.4f && Math.Abs(b.x-a.x)<a.Width+b.Width){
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
        public enum Face {Open,Half,Blink,Happy,Cry}
        static readonly Random expressions=new Random();
        float nextBlink,cryUntil;
        public void PressedBy(Ball upper){
            if(level!=Seed && upper.level!=Seed && upper.invMass<invMass)
                cryUntil=age+.65f;
        }
        bool landed,grew;
        public Face Eyes {
            get {
                if(level==Seed)return Face.Open;
                if(grew && age<.65f)return Face.Happy;
                if(age<cryUntil)return Face.Cry;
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
        public void Celebrate(){
            age=cryUntil=0;grew=true;landed=false;
            spin*=.35f;load=pressure=squash=prevSquash=0;
            Shape();Snapshot(true);
        }
        public float prevX,prevY,prevAngle,visualX;
        public void Snapshot(bool reset=false){
            if(reset)visualX=x;
            prevX=visualX;prevY=y;prevAngle=angle;prevSquash=squash;
        }
        public float x,y,vx,vy,age,angle;
        public int level;
        public float R => Size[level];
        public Ball(int k,float px,float py){level=k;x=px;y=py;Shape();Snapshot(true);}
        public float spin,squash,prevSquash,pressure,load,impact;
        public float Width,Height,invMass,invI;
        float xx,yy,xy;
        // Rotated ellipse, compressed vertically in table coordinates.
        public void Shape(){
            float w=HalfWidth(level),h=HalfHeight(level);
            float rad=angle*Degrees,s=(float)Math.Sin(rad),c=(float)Math.Cos(rad);
            float stretch=1+squash*.45f, shrink=1-squash;
            xx=(w*w*c*c+h*h*s*s)*stretch*stretch;
            yy=(w*w*s*s+h*h*c*c)*shrink*shrink;
            xy=(w*w-h*h)*s*c*stretch*shrink;
            Width=(float)Math.Sqrt(xx);Height=(float)Math.Sqrt(yy);
            invMass=1/(R*R);
            invI=4*invMass/(w*w+h*h);
        }
        public void Support(float nx,float ny,out float rx,out float ry){
            rx=xx*nx+xy*ny;ry=xy*nx+yy*ny;
            float f=1/(float)Math.Sqrt(nx*rx+ny*ry);
            rx*=f;ry*=f;
        }
    }
    const float Degrees=(float)Math.PI/180;
    // Half dimensions relative to Size, fitted to the body excluding ears and decorations.
    static readonly float[] wide={1,.81f,1.04f,1,.97f,1.04f,1,1,.97f,1.02f,1.04f,.84f};
    static readonly float[] tall={1,1.04f,.86f,.96f,.99f,.91f,.98f,.96f,1,.94f,.94f,1.18f};
    public static float HalfWidth(int k)=>Size[k]*wide[k];
    public static float HalfHeight(int k)=>Size[k]*tall[k];
    public List<Ball> balls=new List<Ball>();
    public int score,combo;
    public float danger,cooldown;
    public bool Over => danger>=1.6f;
    public Action<float,float,int> Scored;
    readonly Ball guide=new Ball(0,0,0);
    public float LandingY(int level,float x){
        guide.level=level;guide.x=x;guide.Shape();
        float end=690-guide.Height;
        foreach(var a in balls){
            float dx=a.x-x;
            if(Math.Abs(dx)>=a.Width+guide.Width)continue;
            // For a vertical drop first find a point inside the combined silhouette.
            a.Support(dx>=0?1:-1,0,out float sx,out float sy);
            float low=a.y-a.Height-guide.Height;
            if(low>=end)continue;
            float high=a.y-sy*dx/(sx+Math.Sign(sx)*guide.Width);
            for(int i=0;i<10;i++){
                float mid=(low+high)*.5f;
                if(Overlap(guide,a,dx,a.y-mid,out _,out _,out _,out _,out _,out _,out _))high=mid;
                else low=mid;
            }
            end=Math.Min(end,low);
        }
        return end;
    }
    public void Drop(int level,float x){
        if(Over||cooldown>0)return;
        balls.Add(new Ball(level,Clamp(x,HalfWidth(level)),170));
        cooldown=.48f;
        combo=0;
    }
    public static float Clamp(float x,float r)=>Math.Max(25+r,Math.Min(425-r,x));
    // Normal points from a to b. A null b denotes an immovable wall.
    static void Impulse(Ball a,Ball b,float ax,float ay,float bx,float by,float nx,float ny,float j){
        a.vx-=nx*j*a.invMass;a.vy-=ny*j*a.invMass;
        a.spin-=(ax*ny-ay*nx)*j*a.invI;
        if(b==null)return;
        b.vx+=nx*j*b.invMass;b.vy+=ny*j*b.invMass;
        b.spin+=(bx*ny-by*nx)*j*b.invI;
    }
    static float Denominator(Ball a,float x,float y,float nx,float ny){
        float lever=x*ny-y*nx;
        return a.invMass+lever*lever*a.invI;
    }
    static float Speed(Ball a,float x,float y,float nx,float ny){
        return a.vx*nx+a.vy*ny+a.spin*(x*ny-y*nx);
    }
    void Contact(Ball a,Ball b,float nx,float ny,float ax,float ay,float bx,float by,float depth){
        float fraction=b==null?1:a.invMass/(a.invMass+b.invMass);
        a.x-=nx*depth*fraction;a.y-=ny*depth*fraction;
        if(b!=null){
            b.x+=nx*depth*(1-fraction);b.y+=ny*depth*(1-fraction);
        }
        if(ny>.45f)a.Land();
        if(ny<-.45f&&b!=null)b.Land();
        float speed=Speed(a,ax,ay,nx,ny)-(b==null?0:Speed(b,bx,by,nx,ny));
        if(speed<=0)return;
        if(b!=null){
            if(ny>.45f)b.PressedBy(a);
            else if(ny<-.45f)a.PressedBy(b);
        }
        float j=speed*(speed>100?1.15f:1)/(Denominator(a,ax,ay,nx,ny)+
            (b==null?0:Denominator(b,bx,by,nx,ny)));
        Impulse(a,b,ax,ay,bx,by,nx,ny,j);
        if(ny<0)a.load-=j*ny;
        if(ny>0&&b!=null)b.load+=j*ny;
        if(speed>120){
            float kick=Math.Min(.105f,(speed-120)*.00016f)*Math.Abs(ny);
            a.impact=Math.Max(a.impact,kick);
            if(b!=null)b.impact=Math.Max(b.impact,kick);
        }
        // Contact friction couples sliding and spinning without reversing slip.
        float slip=Speed(a,ax,ay,-ny,nx)-(b==null?0:Speed(b,bx,by,-ny,nx));
        float jt=slip/(Denominator(a,ax,ay,-ny,nx)+(b==null?0:Denominator(b,bx,by,-ny,nx)));
        float limit=j*(b==null?.38f:.26f);
        jt=Math.Max(-limit,Math.Min(limit,jt));
        if(b!=null && speed>150 && Math.Abs(nx)<.15f){
            int side=Math.Abs(nx)>.005f?-Math.Sign(nx*ny):rollSide;
            rollSide=-rollSide;
            jt+=side*j*.09f*(1-Math.Abs(nx)/.15f);
        }
        Impulse(a,b,ax,ay,bx,by,-ny,nx,jt);
    }
    void Bound(Ball a){
        float safe=Clamp(a.x,a.Width);
        if(safe!=a.x){
            int nx=Math.Sign(a.x-safe);
            a.Support(nx,0,out float x,out float y);
            Contact(a,null,nx,0,x,y,0,0,Math.Abs(a.x-safe));
        }
        if(a.y+a.Height>690){
            a.Support(0,1,out float x,out float y);
            Contact(a,null,0,1,x,y,0,0,a.y+a.Height-690);
        }
    }
    // Refine the common normal until the two support points line up tangentially.
    static bool Overlap(Ball a,Ball b,float dx,float dy,out float nx,out float ny,
        out float ax,out float ay,out float bx,out float by,out float depth){
        float d=(float)Math.Sqrt(dx*dx+dy*dy);
        nx=d<.001f?0:dx/d;ny=d<.001f?-1:dy/d;
        for(int k=0;;k++){
            a.Support(nx,ny,out ax,out ay);
            b.Support(-nx,-ny,out bx,out by);
            float x=ax-bx-dx,y=ay-by-dy;
            depth=x*nx+y*ny;
            if(depth<0)return false;
            float error=x*ny-y*nx;
            if(k>=4||Math.Abs(error)<.01f)return true;
            float step=error/(a.R+b.R);
            float f=1/(float)Math.Sqrt(1+step*step);
            float tx=nx-ny*step;
            ny=(ny+nx*step)*f;nx=tx*f;
        }
    }
    public int lastAward;
    void Award(float x,float y,int rank){
        int points=rank*(rank+1)/2+Math.Min(combo,3);
        combo++;
        score+=points;
        lastAward=rank;Scored?.Invoke(x,y,points);
    }
    public void Step(){
        const float dt=Tick;
        if(Over)return;
        cooldown-=dt;
        foreach(var a in balls){
            a.Snapshot();
            a.load=0;a.impact=0;
            a.spin=Math.Max(-8,Math.Min(8,a.spin))*.986f;
            a.angle+=a.spin*dt/Degrees;
            a.Shape();
            a.age+=dt;a.Animate();a.vy+=1250*dt;a.vx*=.994f;
            a.y+=a.vy*dt;a.x+=a.vx*dt;
            Bound(a);
        }
        for(int pass=0;pass<6;pass++)
        for(int i=0;i<balls.Count;i++){
            var a=balls[i];
            for(int j=i+1;j<balls.Count;j++){
                var b=balls[j];
                float dx=b.x-a.x,dy=b.y-a.y;
                if(Math.Abs(dx)>a.Width+b.Width || Math.Abs(dy)>a.Height+b.Height)continue;
                if(!Overlap(a,b,dx,dy,out float nx,out float ny,out float ax,out float ay,
                    out float bx,out float by,out float depth))continue;
                if(a.level==MaxLevel && b.level==MaxLevel){
                    balls.RemoveAt(j);
                    balls.RemoveAt(i--);
                    Award(a.x+dx*.5f,a.y+dy*.5f,MaxLevel+1);
                    a=null;
                    break;
                }
                bool seed=(a.level==Seed)^(b.level==Seed);
                if(seed||(a.level==b.level&&a.level<MaxLevel)){
                    if(seed){
                        if(a.level==Seed){balls[i]=a=b;}
                    }else{
                        a.x+=dx/2;a.y+=dy/2;
                        a.vx=(a.vx+b.vx)*.5f;
                    }
                    balls.RemoveAt(j--);
                    a.level=Math.Min(MaxLevel,a.level+1);
                    a.vy=-65;a.vx*=.35f;
                    a.Celebrate();
                    Bound(a);
                    Award(a.x,a.y-a.R,a.level);
                    continue;
                }
                Contact(a,b,nx,ny,ax,ay,bx,by,depth);
                Bound(b);
            }
            if(a!=null)Bound(a);
        }
        bool high=false;
        foreach(var a in balls){
            // Friction applies once per tick, independent of contact count.
            if(a.y+a.Height>689.8f && Math.Abs(a.vy)<20){
                a.vx*=.98f;a.spin*=.973f;
            }
            float loadRatio=a.load*a.invMass/(1250*dt);
            float target=.09f*loadRatio/(loadRatio+1.3f);
            a.pressure+=(target-a.pressure)*.09f;
            float desired=Math.Min(.13f,a.pressure+a.impact);
            a.squash=Math.Max(desired,a.squash*.93f);
            // Ease horizontal contact corrections without changing the collision geometry.
            float lag=Math.Min(4f,a.R*.15f);
            a.visualX=a.x-Math.Max(-lag,Math.Min(lag,(a.x-a.prevX)*.62f));
            if(a.age>.85f&&a.y-a.Height<232)high=true;
        }
        danger=high?danger+dt:0;
    }
}
