using System;
using System.Collections.Generic;

public class Bowl {
    public const float Tick=1f/120;
    public const int MaxLevel=10; // Zero-based, 11 hamster stages
    public const int Seed=MaxLevel+1;
    public static readonly int[] Size={17,22,28,35,43,52,62,73,85,98,113,11};
    public const int SeedRollCount=50;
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
#if UNITY_6000_7_OR_NEWER
    // Only cosmetic animation timing is shared. It can continue across play sessions.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public class Ball {
        public enum Face {Open,Half,Blink,Happy,Cry}
        static readonly Random expressions=new Random();
        float nextBlink,cryUntil;
        float landing,action,hit,wake,weightUntil;
        bool readNext;
        public float gesture,nap;
        public bool Startled=>landed&&level==5&&age<wake;
        public bool Wink=>level==2&&gesture>.1f;
        public void Bump(float speed,bool above){
            if(above)weightUntil=age+.09f;
            if(speed<65)return;
            if(level==3)hit=age+.85f;
            if(level==5){
                if(nap>0)wake=age+.46f;
                nap=0;Schedule();
            }
        }
        void Schedule(){action=age+2.1f+3.2f*(float)expressions.NextDouble();}
        public void Act(bool seed){
            if(!landed)return;
            float t=age-action;
            switch(level){
                case 0:case 7:
                    float u=Math.Min(1,(age-landing)/.82f);
                    gesture=(float)Math.Abs(Math.Sin(u*7.85f))*(1-u)*1.2f;
                    if(level==7&&t>=0){
                        gesture=Math.Max(0,Math.Min(1,Math.Min(t,1.1f-t)*3));
                        if(t>=1.1f)Schedule();
                    }
                    break;
                case 1:case 8:
                    bool active=level==1?seed:age<weightUntil||t>=0;
                    if(level==8&&t>=1.25f)Schedule();
                    gesture=Math.Max(0,Math.Min(1,gesture+(active?6:-4)*Tick));
                    break;
                case 3:
                    if(t>=0){hit=age+.85f;Schedule();}
                    float shy=Math.Max(0,Math.Min(1,(hit-age)*2));
                    gesture=Math.Min(shy,gesture+Tick*5);
                    break;
                case 2:
                    if(t<0)return;
                    if(t>=1.08f){gesture=0;Schedule();return;}
                    gesture=(float)Math.Abs(Math.Sin(2*Math.PI*t/1.08));
                    break;
                case 6:
                    if(t<0)return;
                    // Positive poses adjust the glasses, negative poses unfold the book.
                    float span=readNext?1.9f:1.05f;
                    if(t>=span){gesture=0;readNext=!readNext;Schedule();return;}
                    gesture=readNext?-Math.Min(1,Math.Min(t,span-t)*3):
                        Math.Min(t/.77f,(span-t)/.28f);
                    break;
                case 5:
                    if(Math.Abs(vx)>6||Math.Abs(vy)>24||Math.Abs(spin)>.14f||age<cryUntil){
                        if(nap>0||t>=0)Schedule();
                        nap=0;
                    }else if(t>=0){
                        nap=t;
                        if(t>3.2f){nap=0;Schedule();}
                    }
                    break;
                default:
                    if(t<0)return;
                    int cycles=level==4||level==9?3:1;
                    float duration=cycles==3?1.26f:1.05f;
                    if(t>=duration){gesture=0;Schedule();return;}
                    float wave=(float)Math.Sin(Math.PI*cycles*t/duration);
                    gesture=wave*wave;
                    break;
            }
        }
        public bool PressedBy(Ball upper){
            if(level!=Seed && upper.level!=Seed && upper.invMass<invMass){
                bool fresh=cryUntil<=age;
                cryUntil=age+.65f;
                return fresh;
            }
            return false;
        }
        bool landed,grew;
        public Face Eyes {
            get {
                if(level==Seed)return Face.Open;
                if(grew && age<.65f)return Face.Happy;
                if(age<cryUntil)return Face.Cry;
                if(level==5&&nap>0)return Face.Blink;
                if(Startled)return Face.Open;
                if(!landed || age<nextBlink)return Face.Open;
                float t=age-nextBlink;
                return t<.045f || t>.145f ? Face.Half : Face.Blink;
            }
        }
        public bool Land(){
            if(landed || level==Seed)return false;
            landed=true;
            landing=age;Schedule();
            nextBlink=age+.8f+1.6f*(float)expressions.NextDouble();
            return !grew;
        }
        public void Animate(){
            if(landed && age>=nextBlink+.19f)
                nextBlink=age+2f+3f*(float)expressions.NextDouble();
        }
        public void Celebrate(){
            age=cryUntil=0;grew=true;landed=false;
            gesture=nap=wake=hit=weightUntil=0;readNext=false;
            spin*=.35f;load=pressure=squash=prevSquash=0;
            Shape();Snapshot(true);
        }
        public float prevX,prevY,prevAngle,visualX;
        float drawnX,drawnY,drawnAngle,drawnSquash;
        // Ignore subpixel corrections. Gradually release the margin during real motion.
        static float Filter(float shown,float target,float margin){
            float delta=target-shown;
            if(Math.Abs(delta)<=margin)return shown;
            float offset=Math.Max(0,margin-(Math.Abs(delta)-margin)*.25f);
            return target-Math.Sign(delta)*offset;
        }
        public void Stabilize(ref float px,ref float py,ref float tilt,ref float squeeze){
            float margin=age<.3f?0:.45f;
            px=drawnX=Filter(drawnX,px,margin);
            py=drawnY=Filter(drawnY,py,margin);
            tilt=drawnAngle=Filter(drawnAngle,tilt,margin/(R*Degrees));
            squeeze=drawnSquash=Filter(drawnSquash,squeeze,margin/R);
        }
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
        // Ear centres and radii in the 128-unit Art.cs canvas, including the outline.
        internal static readonly int[] earX={37,30,44,37,35,41,34,33,37,39,38};
        static readonly int[] earY={30,23,34,25,23,29,23,22,24,27,26};
        internal static readonly int[] earRadius={14,17,14,18,16,14,18,15,17,16,18};
        internal readonly Part[] parts=new Part[3];
        internal int count;
        internal float left,right,top,bottom;
        public void Shape(){
            float w=HalfWidth(level),h=HalfHeight(level);
            float rad=angle*Degrees,s=(float)Math.Sin(rad),c=(float)Math.Cos(rad);
            float stretch=1+squash*.45f, shrink=1-squash;
            parts[0].Set(0,0,w,h,s,c,stretch,shrink);
            Width=left=right=parts[0].w;
            Height=top=bottom=parts[0].h;
            invMass=1/(R*R);
            invI=4*invMass/(w*w+h*h);
            count=level==Seed?1:3;
            for(int i=1;i<count;i++){
                float scale=R*1.1f/64;
                float x0=(i==1?-1:1)*earX[level]*scale,y0=(earY[level]-64)*scale;
                float r=earRadius[level];
                parts[i].Set(x0,y0,(r+2)*scale,((level==1?20:r)+2)*scale,s,c,stretch,shrink);
                var p=parts[i];
                left=Math.Max(left,p.w-p.x);right=Math.Max(right,p.w+p.x);
                top=Math.Max(top,p.h-p.y);bottom=Math.Max(bottom,p.h+p.y);
            }
        }
    }
    internal struct Part {
        public float x,y,w,h,r;
        float xx,yy,xy;
        public void Set(float u,float v,float a,float b,float s,float c,float sx,float sy){
            x=(u*c-v*s)*sx;y=(u*s+v*c)*sy;
            xx=(a*a*c*c+b*b*s*s)*sx*sx;
            yy=(a*a*s*s+b*b*c*c)*sy*sy;
            xy=(a*a-b*b)*s*c*sx*sy;
            w=(float)Math.Sqrt(xx);h=(float)Math.Sqrt(yy);r=(w+h)*.5f;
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
    public static float DropWidth(int k)=>k==Seed?HalfWidth(k):Math.Max(HalfWidth(k),
        Size[k]*1.1f/64*(Ball.earX[k]+Ball.earRadius[k]+2));
    public static float HalfHeight(int k)=>Size[k]*tall[k];
    public List<Ball> balls=new List<Ball>();
    public int score,combo;
    public float danger,cooldown;
    public bool Over => danger>=1.6f;
    public Action<float,float,int> Scored;
    public Action<bool,int> ContactSound;
    public bool ateSeed;
    readonly Ball guide=new Ball(0,0,0);
    public float LandingY(int level,float x){
        guide.level=level;guide.x=x;guide.Shape();
        float end=690-guide.bottom;
        foreach(var a in balls){
            if(a.y-a.top-guide.bottom>=end)continue;
            for(int i=0;i<guide.count;i++)
            for(int j=0;j<a.count;j++){
                var g=guide.parts[i];var p=a.parts[j];
                float dx=a.x-x+p.x-g.x,dy=a.y+p.y-g.y;
                if(Math.Abs(dx)>=p.w+g.w)continue;
                float low=dy-p.h-g.h;
                if(low>=end)continue;
                // The guide is upright. Interpolate to the side contact for an interior point.
                p.Support(1,0,out float sx,out float sy);
                float high=dy-sy*dx/(sx+g.w);
                for(int k=0;k<12;k++){
                    float mid=(low+high)*.5f;
                    if(Overlap(g,p,dx,dy-mid,out _,out _,out _,out _,out _,out _,out _))high=mid;
                    else low=mid;
                }
                end=Math.Min(end,low);
            }
        }
        return end;
    }
    public void Drop(int level,float x){
        if(Over||cooldown>0)return;
        balls.Add(new Ball(level,Clamp(x,DropWidth(level)),170));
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
        if(ny>.45f&&a.Land())ContactSound?.Invoke(false,a.level);
        if(ny<-.45f&&b!=null&&b.Land())ContactSound?.Invoke(false,b.level);
        float speed=Speed(a,ax,ay,nx,ny)-(b==null?0:Speed(b,bx,by,nx,ny));
        if(b!=null){a.Bump(speed,ny<-.45f);b.Bump(speed,ny>.45f);}
        if(speed<=0)return;
        if(b!=null){
            if(ny>.45f&&b.PressedBy(a))ContactSound?.Invoke(true,b.level);
            else if(ny<-.45f&&a.PressedBy(b))ContactSound?.Invoke(true,a.level);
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
        if(a.x-a.left>=25&&a.x+a.right<=425&&a.y+a.bottom<=690)return;
        for(int i=0;i<a.count;i++){
            var p=a.parts[i];
            float cx=a.x+p.x,cy=a.y+p.y;
            float safe=Clamp(cx,p.w);
            if(safe!=cx){
                int nx=Math.Sign(cx-safe);
                p.Support(nx,0,out float x,out float y);
                Contact(a,null,nx,0,x+p.x,y+p.y,0,0,Math.Abs(cx-safe));
            }
            if(cy+p.h>690){
                p.Support(0,1,out float x,out float y);
                Contact(a,null,0,1,x+p.x,y+p.y,0,0,cy+p.h-690);
            }
        }
    }
    // Resolve the deepest contact per pair per pass. Levers are relative to the body.
    static bool Touch(Ball a,Ball b,float dx,float dy,out float nx,out float ny,
        out float ax,out float ay,out float bx,out float by,out float depth){
        nx=ny=ax=ay=bx=by=0;depth=-1;
        for(int i=0;i<a.count;i++)
        for(int j=0;j<b.count;j++){
            var p=a.parts[i];var q=b.parts[j];
            float x=dx+q.x-p.x,y=dy+q.y-p.y;
            if(Math.Abs(x)>p.w+q.w||Math.Abs(y)>p.h+q.h)continue;
            if(!Overlap(p,q,x,y,out float u,out float v,out float x1,out float y1,
                out float x2,out float y2,out float d)||d<=depth)continue;
            nx=u;ny=v;depth=d;
            ax=x1+p.x;ay=y1+p.y;bx=x2+q.x;by=y2+q.y;
        }
        return depth>=0;
    }
    // Refine the common normal until the two support points line up tangentially.
    static bool Overlap(Part a,Part b,float dx,float dy,out float nx,out float ny,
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
            float step=error/(a.r+b.r);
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
    public bool seedReady;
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
                if(dx>a.right+b.left||-dx>a.left+b.right||dy>a.bottom+b.top||-dy>a.top+b.bottom)continue;
                if(!Touch(a,b,dx,dy,out float nx,out float ny,out float ax,out float ay,
                    out float bx,out float by,out float depth))continue;
                if(a.level==MaxLevel && b.level==MaxLevel){
                    balls.RemoveAt(j);
                    balls.RemoveAt(i--);
                    ateSeed=false;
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
                    ateSeed=seed;
                    Award(a.x,a.y-a.R,a.level);
                    continue;
                }
                Contact(a,b,nx,ny,ax,ay,bx,by,depth);
                Bound(b);
            }
            if(a!=null)Bound(a);
        }
        bool high=false,seedVisible=seedReady||balls.Exists(ball=>ball.level==Seed);
        foreach(var a in balls){
            a.Act(seedVisible);
            // Friction applies once per tick, independent of contact count.
            if(a.y+a.bottom>689.8f && Math.Abs(a.vy)<20){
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
            if(a.age>.85f&&a.y-a.top<232)high=true;
        }
        danger=high?danger+dt:0;
    }
}
