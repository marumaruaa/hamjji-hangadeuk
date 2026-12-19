using System;
using System.Collections.Generic;

// Local room simulation. Its random choices never consume gameplay rolls.
public sealed class RoomLife {
    public enum Facing { Front, Left, Right, Back }
    public enum Line { Personal, Squeak, Chirp, Hello, Tickles, Again, Play, Friend, Share, Awake, Book, Snack,
        Swing, Higher, Catch, Duck, Dango, Flower, Shower, Roast, Burn, Tent, Log, Glow, Nut, Lantern, Wish, Crown, Shell, Float, Dance, Fish, Pearl, Whale, Orbit, Moon, Launch, Stardust, Visitor }
    public enum Activity { None, Swing, Pond, Picnic, Catch, Friend, Roast, Tent, Log, Glow, Nut, Crown, Shell, Float, Dance, Fish, Orbit, Moon, Launch }
    readonly Random chatter;
    public Pet speaker;
    public Line line;
    public float speechTime;
    float quiet=1.25f;
    int position;
    public struct BubblePoint {public float x,y;}
    // Keep the previous placement until another face crosses it.
    public BubblePoint Bubble(float width){
        float best=float.MaxValue;
        var result=new BubblePoint();
        int previous=position;
        for(int i=-1;i<12;i++){
            int slot=i<0?previous:i;
            int col=slot%3;
            float shift=col==0?0:(col==1?-1:1)*(width*.5f-12);
            float x=Math.Max(6,Math.Min(444-width,speaker.x-width*.5f+shift));
            float cy=speaker.y-speaker.lift;
            float y=slot/3%2==0?cy-speaker.radius-54:cy+speaker.radius+20;
            if(slot>=6)y+=y<cy?-36:36;
            if(y+34>593||y<6)continue;
            float cost=0;
            foreach(var other in pets){
                if(other==speaker)continue;
                float ox=other.x,oy=other.y-other.lift;
                float dx=Math.Max(0,Math.Max(x-ox,ox-x-width));
                float dy=Math.Max(0,Math.Max(y-oy,oy-y-34));
                float r=other.radius*.8f+3;
                cost+=Math.Max(0,r*r-dx*dx-dy*dy);
            }
            if(cost>=best)continue;
            best=cost;position=slot;result=new BubblePoint{x=x,y=y};
            if(cost==0)break;
        }
        return result;
    }
    void Say(Pet p,Line words){
        if(p.id>=6&&p.id<=9&&(words==Line.Personal||words==Line.Again||words==Line.Book))
            p.signatureLine=(p.signatureLine+1)%6;
        position=0;
        speaker=p;line=words;speechTime=2.1f;
        quiet=2.3f+2.5f*(float)chatter.NextDouble();
    }
    void Talk(float dt){
        if(speaker!=null){
            speechTime-=dt;
            if(speechTime<=0||speaker.body.nap>0)speaker=null;
            return;
        }
        quiet-=dt;
        if(quiet>0||pets.Count==0)return;
        int start=chatter.Next(pets.Count);
        for(int i=0;i<pets.Count;i++){
            var p=pets[(start+i)%pets.Count];
            if(p.body.nap>0||p.facing==Facing.Back||p==held||p.activity!=Activity.None)continue;
            Line words=p.reading?Line.Book:p.id==4&&p.favorite&&p.wait>0?Line.Snack:
                chatter.Next(2)==0?Line.Personal:chatter.Next(2)==0?Line.Squeak:Line.Chirp;
            Say(p,words);
            return;
        }
        quiet=.4f;
    }
    public sealed class Pet {
        public Bowl.Ball body;
        public int id=>body.level;
        public float x,y,tx,ty,wait,heart,smile,phase,walking,travel;
        public Activity activity,destination;
        public float jump,blossom;
        public bool favorite,burnt;
        internal bool introduced;
        public Facing facing;
        public float stride;
        public int frame=>((int)stride)&3;
        public float radius=>24+id*.82f;
        public int signatureLine;
        public bool reading=>id==6&&favorite&&wait>0&&smile<=0;
        public float lift=>activity!=Activity.None?jump:id==9?10+4*(float)Math.Sin(phase*2):
            walking*(id==1?10:3)*(float)Math.Abs(Math.Sin(phase*7));
        public void Delight(){
            facing=Facing.Front;
            heart=1.1f;smile=.75f;body.nap=0;wait=Math.Max(wait,1.1f);
        }
    }
    readonly Random rng;
    public readonly List<Pet> pets=new List<Pet>();
    public Pet focus;
    public Pet giver,receiver;
    public float gift;
    float meet=3;
    float Roll(float a,float b)=>a+(b-a)*(float)rng.NextDouble();
    static readonly int[] spotsX={152,225,305,75,383,65,102,315,164,285,225};
    static readonly int[] spotsY={235,326,418,492,288,215,363,211,472,280,419};
    public RoomLife(int mask,int seed){
        rng=new Random(seed);
        chatter=new Random(seed^3719);
        for(int i=0;i<=Bowl.MaxLevel;i++){
            if((mask&(1<<i))==0)continue;
            var pet=new Pet{body=new Bowl.Ball(i,0,0),x=spotsX[i],y=spotsY[i],
                phase=Roll(0,5),favorite=true,wait=Roll(.6f,2.8f)};
            pet.body.Land();pets.Add(pet);
        }
    }
    void Plan(Pet p){
        p.favorite=!p.favorite&&rng.Next(3)!=0;
        p.tx=p.favorite?spotsX[p.id]:Roll(48,402);
        p.ty=p.favorite?spotsY[p.id]:Roll(295,549);
        p.travel=7;
        // The prankster and the fluffy hamster seek company on their walks.
        if((p.id==2||p.id==8)&&pets.Count>1){
            var friend=pets[(pets.IndexOf(p)+rng.Next(1,pets.Count))%pets.Count];
            p.tx=friend.x+(friend.x<225?58:-58);
            p.ty=friend.y;
        }
        if(camp)p.ty=Math.Max(286,p.ty);
        // Keep the heading for the trip so spacing corrections don't flip the sprite.
        float dx=p.tx-p.x,dy=p.ty-p.y;
        p.facing=Math.Abs(dy)>Math.Abs(dx)*.9f
            ?(dy<0?Facing.Back:Facing.Front)
            :(dx<0?Facing.Left:Facing.Right);
    }
    void Greet(){
        if(pets.Count<2||gift>0)return;
        int start=rng.Next(pets.Count);
        for(int i=0;i<pets.Count;i++){
            var p=pets[(i+start)%pets.Count];
            if(p.smile>0||p.body.nap>0||Busy(p))continue;
            foreach(var q in pets){
                if(q==p||q.body.nap>0||q.smile>0||Busy(q))continue;
                float dx=p.x-q.x,dy=p.y-q.y;
                if(dx*dx+dy*dy>85*85)continue;
                if(picnic||camp||ocean||space){ShareTreat(p,q);return;}
                p.Delight();q.Delight();
                if(p.id==8||q.id==8)p.wait=q.wait=3;
                if(p.id==10||q.id==10){
                    giver=p.id==10?p:q;receiver=giver==p?q:p;gift=1;
                    if(speaker==null)Say(giver,Line.Share);
                }else if(speaker==null&&quiet<1.6f){
                    Say(p,chatter.Next(2)==0?Line.Play:Line.Friend);
                }
                return;
            }
        }
    }
    public void Step(float dt){
        if((camp||ocean||space)&&SpecialStep(dt))return;
        gift=Math.Max(0,gift-dt);
        if(picnic)PicnicStep(dt);
        meet-=dt;
        if(meet<=0){Greet();meet=Roll(3,6);}
        foreach(var p in pets){
            p.phase+=dt;p.heart=Math.Max(0,p.heart-dt);p.smile=Math.Max(0,p.smile-dt);
            var b=p.body;b.age+=dt;b.Animate();
            if(p==held)continue;
            p.blossom=Math.Max(0,p.blossom-dt);
            if(p.activity!=Activity.None){
                ActivityStep(p,dt);
                continue;
            }
            bool moving=p.wait<=0;
            if(!moving){
                p.wait-=dt;
                if(p.wait<=0)Plan(p);
            }else{
                float dx=p.tx-p.x,dy=p.ty-p.y,d=(float)Math.Sqrt(dx*dx+dy*dy);
                p.travel-=dt;
                if(d<2||p.travel<=0){
                    if(p.destination!=Activity.None&&d<20){
                        StartActivity(p,p.destination,false);continue;
                    }
                    p.destination=Activity.None;
                    p.facing=Facing.Front;
                    if(d>50)p.favorite=false;
                    p.wait=Roll(1.4f,4)+(p.id==5&&p.favorite?4:0);
                }else{
                    float speed=p.destination!=Activity.None?108:p.id==1?93:p.id==5?34:52+p.id;
                    float step=Math.Min(1,dt*speed/d);
                    p.stride=(p.stride+d*step/6f)%4;
                    p.x+=dx*step;p.y+=dy*step;
                }
            }
            p.walking+=((moving?1:0)-p.walking)*Math.Min(1,dt*14);
            float pulse=.5f-.5f*(float)Math.Cos(p.phase*6);
            b.nap=p.id==5&&p.favorite&&!moving&&p.smile<=0?p.phase:0;
            float previousGesture=b.gesture;
            b.gesture=0;
            switch(p.id){
                case 0: case 1:b.gesture=pulse*(moving?1:.45f);break;
                case 2:
                    if(!moving&&p.smile<=0&&p.wait<1.1f&&p.wait>0)
                        b.gesture=(float)Math.Sin(Math.PI*p.wait/1.1);
                    break;
                case 6:
                    if(p.smile>0)b.gesture=Math.Min(1,p.smile*3);
                    else if(p.reading)b.gesture=-Math.Min(1,Math.Min(p.wait*3,-Math.Min(0,previousGesture)+dt*4));
                    else b.gesture=Math.Max(0,1-Math.Abs(p.phase%4-2)*2);
                    break;
                case 10:b.gesture=Math.Max(0,1-Math.Abs(p.phase%4-2)*3);break;
                case 3:
                    if(p.smile>0)b.gesture=Math.Min(1,Math.Min(.75f-p.smile,p.smile)*6);
                    else if(!moving&&p.phase%4.5f<1.4f)
                        b.gesture=.5f-.5f*(float)Math.Cos(p.phase%4.5f*(2*Math.PI/1.4));
                    break;
                case 7: case 8:
                    if(p.smile>0)b.gesture=Math.Min(1,Math.Min(.75f-p.smile,p.smile)*5);
                    else if(!moving){
                        float duration=p.id==7?1.2f:1.8f;
                        float elapsed=p.phase%4.4f;
                        b.gesture=Math.Max(0,Math.Min(1,Math.Min(elapsed,duration-elapsed)*2.5f));
                    }
                    break;
                case 4:
                    // Three small bites followed by a pause.
                    float bite=p.phase%4.2f;
                    if(!moving&&bite<1.26f)
                        b.gesture=.5f-.5f*(float)Math.Cos(bite*(2*Math.PI/.42));
                    break;
                case 9:b.gesture=p.smile>0?.5f-.5f*(float)Math.Cos(p.smile*24):pulse;break;
            }
        }
        // Soft spacing lets friends rest side by side without covering one another.
        for(int i=0;i<pets.Count;i++){
            var p=pets[i];
            for(int j=0;j<i;j++){
                var q=pets[j];
                float dx=p.x-q.x,dy=p.y-q.y,d=(float)Math.Sqrt(dx*dx+dy*dy);
                if(d<.001f){dx=d=1;dy=0;}
                float push=(p.radius+q.radius+3-d)*.5f*Math.Min(1,dt*24);
                if(push<=0)continue;
                dx*=push/d;dy*=push/d;
                if(p==held||q==held)continue;
                if(!Anchored(p)){p.x+=dx;p.y+=dy;}
                if(!Anchored(q)){q.x-=dx;q.y-=dy;}
            }
        }
        foreach(var p in pets){
            if(!Anchored(p)){
                p.x=Math.Max(39,Math.Min(411,p.x));
                p.y=Math.Max(camp?130:207,Math.Min(553,p.y));
                if(camp&&p.destination==Activity.None&&p.y<279)p.y=Math.Min(279,p.y+dt*115);
            }
        }
        Talk(dt);
    }
    public Pet Nearest(float x,float y,Pet except=null){
        Pet hit=null;
        float nearest=float.MaxValue;
        foreach(var p in pets){
            if(p==except)continue;
            float dx=x-p.x,dy=y-p.y+p.lift,d=dx*dx+dy*dy;
            if(d<nearest&&d<(p.radius+7)*(p.radius+7)){hit=p;nearest=d;}
        }
        return hit;
    }
    public bool Tap(float x,float y){
        Pet hit=Nearest(x,y);
        if(hit==null)return false;
        if((camp||ocean||space)&&(hit.activity!=Activity.None||hit.destination!=Activity.None))StopActivity(hit);
        if(picnic&&hit==rider){PushSwing();focus=hit;return true;}
        Line reply=hit.body.nap>0?Line.Awake:hit==focus&&speaker==hit?Line.Again:
            !hit.introduced?Line.Personal:
            chatter.Next(3)==0?Line.Hello:chatter.Next(2)==0?Line.Tickles:Line.Personal;
        if(reply==Line.Personal)hit.introduced=true;
        focus=hit;hit.Delight();Say(hit,reply);return true;
    }

    // The picnic clock and actions only run in the garden. Coordinates are local to the room.
    public bool picnic {get;private set;}
    public Pet held,rider;
    public float swingAngle,duckPhase,duckRush,rain,rainX;
    public bool blossomStorm;
    float swingTime,boost,nextVisit,nextRain;
    bool Busy(Pet p)=>p==held||p.activity!=Activity.None||p.destination!=Activity.None;
    public void SetActivities(bool enabled,bool campsite=false,bool sea=false,bool galaxy=false){
        if(picnic==enabled&&camp==campsite&&ocean==sea&&space==galaxy)return;
        if(eventTime>0)EndRoomEvent();
        space=galaxy;ocean=sea;seaTime=0;camp=campsite;eventTime=surprise=glowTime=nutTime=campTime=0;lightsOff=false;
        picnic=enabled;held=rider=speaker=giver=receiver=null;
        swingAngle=swingTime=boost=duckRush=rain=gift=0;
        blossomStorm=false;nextVisit=3;nextRain=Roll(45,90);
        foreach(var p in pets){
            if(p.activity!=Activity.None||p.destination!=Activity.None)StopActivity(p);
            p.blossom=0;p.y=Math.Max(camp?279:207,p.y);p.burnt=false;
        }
    }
    void StopActivity(Pet p){
        if(p==rider){rider=null;swingAngle=0;boost=0;}
        p.activity=p.destination=Activity.None;p.jump=0;p.wait=.45f;p.burnt=false;if(!camp)p.y=Math.Max(207,p.y);
        p.facing=Facing.Front;p.walking=0;p.body.nap=0;p.favorite=false;
    }
    void SendTo(Pet p,Activity act,float x,float y){
        p.destination=act;p.tx=x;p.ty=y;p.wait=0;p.travel=5;p.favorite=false;
        p.facing=Math.Abs(x-p.x)>Math.Abs(y-p.y)?(x<p.x?Facing.Left:Facing.Right):
            (y<p.y?Facing.Back:Facing.Front);
    }
    Pet Available(float x,float y){
        Pet nearest=null;float best=float.MaxValue;
        foreach(var p in pets){
            if(Busy(p)||p.body.nap>0||p.smile>0)continue;
            float d=(x-p.x)*(x-p.x)+(y-p.y)*(y-p.y);
            if(d<best){nearest=p;best=d;}
        }
        return nearest;
    }
    void Invite(float x,float y,Activity act){
        var p=Available(x,y);
        if(p!=null)SendTo(p,act,x,y);
    }
    public void InvitePicnic(){
        Invite(206,465,Activity.Picnic);
        Invite(292,465,Activity.Picnic);
        Invite(249,393,Activity.Picnic);
    }
    void StartActivity(Pet p,Activity act,bool direct){
        StopActivity(p);
        if(act==Activity.Swing&&rider!=null){
            if(!direct)return;
            var old=rider;StopActivity(old);old.x=130;old.y=253;
        }
        p.activity=act;p.wait=act==Activity.Swing?6:act==Activity.Catch?3:4;
        p.smile=.6f;
        if(space&&act!=Activity.Friend){
            p.wait=6;
            if(act==Activity.Orbit||act==Activity.Moon||act==Activity.Launch){
                foreach(var q in pets)if(q!=p&&q.activity==act){StopActivity(q);q.y=292;}
                p.x=act==Activity.Moon?72:act==Activity.Launch?366:225;
                p.y=act==Activity.Launch?142:228;
            }
            if(direct||speaker==null)Say(p,act==Activity.Orbit?Line.Orbit:act==Activity.Moon?Line.Moon:
                act==Activity.Launch?Line.Launch:Line.Float);
            return;
        }
        if(ocean&&act!=Activity.Friend){BeginSea(p,act,direct);return;}
        if(camp&&act!=Activity.Friend){BeginCamp(p,act,direct);return;}
        Line words=Line.Play;
        switch(act){
            case Activity.Swing:
                rider=p;p.x=65;p.y=225-p.radius*.75f;swingTime=0;words=Line.Swing;break;
            case Activity.Pond:
                p.y=211;p.facing=Facing.Back;words=Line.Duck;break;
            case Activity.Picnic:
                p.wait=p.id==4?5.4f:3.6f;words=Line.Dango;
                if(direct){
                    Invite(p.x<225?p.x+76:p.x-76,p.y,act);
                    Invite(p.x,p.y<410?p.y+75:p.y-75,act);
                }
                break;
            case Activity.Catch:words=Line.Play;break;
        }
        if(direct||speaker==null)Say(p,words);
    }
    void ActivityStep(Pet p,float dt){
        float before=p.wait;p.wait-=dt;
        if(p.wait<=0){StopActivity(p);return;}
        if(space){
            float u=1-p.wait/6;
            float ramp=Math.Min(1,Math.Min(u,1-u)*6);
            if(p.activity==Activity.Orbit){
                double angle=2*Math.PI*u;
                p.x=225+94*(float)Math.Sin(angle)*ramp;
                p.jump=(130-40*(float)Math.Cos(angle)+28*(float)Math.Sin(angle))*ramp;
            }else if(p.activity==Activity.Moon)p.jump=(143+11*(float)Math.Sin(4*Math.PI*u))*ramp;
            else if(p.activity==Activity.Launch)p.jump=92*(float)Math.Pow(Math.Sin(Math.PI*u),2);
            else if(p.activity==Activity.Float)p.jump=95*(float)Math.Pow(Math.Sin(2*Math.PI*u),2);
            return;
        }
        if(ocean){
            float u=1-p.wait/5;
            if(p.activity==Activity.Float)p.jump=105*(float)Math.Pow(Math.Sin(Math.PI*u),2);
            if(p.activity==Activity.Dance)p.jump=16*(float)Math.Abs(Math.Sin(u*5*Math.PI));
            if(p.activity==Activity.Fish)p.jump=7*(float)Math.Abs(Math.Sin(u*3*Math.PI));
            if(p.activity!=Activity.Shell&&before>1.2f&&p.wait<=1.2f)p.Delight();
            return;
        }
        if(camp){CampActivity(p,before);return;}
        if(p==rider){
            swingTime+=dt;boost=Math.Max(0,boost-dt);
            float amplitude=10+6*Math.Min(1,boost);
            swingAngle=amplitude*(float)Math.Sin(swingTime*3.3f)*Math.Min(1,p.wait*2);
            double a=swingAngle*Math.PI/180;
            float len=142-p.radius*.75f;
            p.x=65-len*(float)Math.Sin(a);p.y=83+len*(float)Math.Cos(a);
            if(Math.Abs(swingAngle)>8)p.smile=.3f;
        }else if(p.activity==Activity.Catch){
            float u=Math.Max(0,1-Math.Abs(p.wait-1.9f)/.31f);
            p.jump=27*u*(2-u);
            if(before>1.9f&&p.wait<=1.9f){
                p.blossom=3;p.Delight();
                if(speaker==null||speaker==p)Say(p,Line.Catch);
            }
        }else if(p.activity==Activity.Picnic){
            p.body.gesture=.5f+.5f*(float)Math.Cos(p.wait*10);
            if(p.wait<.6f)p.smile=.4f;
        }else if(p.activity==Activity.Pond&&p.wait<1){
            p.facing=Facing.Front;p.smile=.35f;
        }
    }
    public bool space {get;private set;}
    public void SpaceTap(float x,float y){
        if(!space||held!=null||eventTime>0)return;
        var act=Target(x,y);
        if(act==Activity.Friend||act==Activity.None)return;
        var p=Available(x,y);
        if(p==null)foreach(var candidate in pets)if(candidate.activity!=Activity.Friend){p=candidate;break;}
        if(p!=null)StartActivity(p,act,true);
    }
    void SpaceStep(float dt){
        if(gift>0&&gift<=dt&&receiver!=null){receiver.Delight();receiver.blossom=3;}
        nextVisit-=dt;
        if(nextVisit>0||held!=null)return;
        nextVisit=Roll(6,9);
        switch(rng.Next(4)){
            case 0:Invite(225,228,Activity.Orbit);break;
            case 1:Invite(72,228,Activity.Moon);break;
            case 2:Invite(366,228,Activity.Launch);break;
            default:Invite(Roll(100,350),365,Activity.Float);break;
        }
    }
    public bool ocean {get;private set;}
    public float seaTime;
    void BeginSea(Pet p,Activity a,bool direct){
        p.wait=5;
        Line words;
        switch(a){
            case Activity.Crown:p.x=228;p.y=151;words=Line.Crown;break;
            case Activity.Shell:
                p.x=p.x<225?76:374;p.y=182;p.smile=0;words=Line.Shell;break;
            case Activity.Dance:p.x=p.x<225?95:355;p.y=261;words=Line.Dance;break;
            case Activity.Fish:p.x=Math.Max(85,Math.Min(365,p.x));p.y=259;words=Line.Fish;break;
            default:p.y=Math.Max(248,p.y);words=Line.Float;break;
        }
        if(Anchored(p))foreach(var other in pets){
            if(other==p||other.activity!=a||other.x!=p.x)continue;
            StopActivity(other);other.y=250;
        }
        if(direct||speaker==null)Say(p,words);
    }
    public void SeaTap(float x,float y){
        if(!ocean||eventTime>0)return;
        var act=Target(x,y);
        if(act==Activity.Friend||act==Activity.None)return;
        var p=Available(x,235);
        if(p==null)foreach(var q in pets)if(q!=held&&q.activity!=Activity.Friend){p=q;break;}
        if(p==null)return;
        if(act==Activity.Float){StartActivity(p,act,true);return;}
        StopActivity(p);SendTo(p,act,Math.Max(54,Math.Min(396,x)),225);
    }
    void SeaStep(float dt){
        seaTime+=dt;
        if(gift>0&&gift<=dt&&receiver!=null){receiver.Delight();receiver.blossom=3;}
        nextVisit-=dt;
        if(nextVisit>0||held!=null)return;
        nextVisit=Roll(6,10);
        switch(rng.Next(5)){
            case 0:Invite(228,215,Activity.Crown);break;
            case 1:Invite(rng.Next(2)==0?76:374,229,Activity.Shell);break;
            case 2:Invite(rng.Next(2)==0?95:355,261,Activity.Dance);break;
            case 3:Invite(225,259,Activity.Fish);break;
            default:Invite(Roll(90,355),340,Activity.Float);break;
        }
    }
    public bool camp,lightsOff;
    public float eventTime,campTime,surprise,glowTime,nutTime,glowX,glowY,nutX;
    public int wish;
    bool Anchored(Pet p)=>p.activity==Activity.Orbit||p.activity==Activity.Moon||p.activity==Activity.Launch||p.activity==Activity.Crown||p.activity==Activity.Shell||p==rider||p.activity==Activity.Tent||p.activity==Activity.Log||p.activity==Activity.Roast;
    void BeginCamp(Pet p,Activity a,bool direct){
        Line words;
        switch(a){
            case Activity.Tent:
                p.x=p.x<225?61:357;p.y=p.x<225?166:151;
                p.wait=6;p.smile=0;words=Line.Tent;break;
            case Activity.Log:
                p.x=p.x<82?51:113;p.y=236-p.radius*.68f;words=Line.Log;break;
            case Activity.Roast:
                p.x=p.x<226?166:286;p.y=217;p.wait=5;words=Line.Roast;
                p.burnt=rng.Next(5)==0;break;
            case Activity.Nut:nutTime=0;p.wait=2.5f;words=Line.Nut;break;
            default:p.wait=2.6f;words=Line.Glow;break;
        }
        if(Anchored(p))foreach(var q in pets){
            if(q==p||q.activity!=a||q.x!=p.x)continue;
            StopActivity(q);q.y=300;
        }
        if(direct||speaker==null)Say(p,words);
    }
    void CampActivity(Pet p,float before){
        if(p.activity==Activity.Roast&&before>1.65f&&p.wait<=1.65f){
            if(p.burnt){p.smile=0;Say(p,Line.Burn);}
            else p.Delight();
        }
        if(p.activity==Activity.Glow){
            p.jump=17*Math.Max(0,(float)Math.Sin(p.wait*6));
            p.smile=.3f;
        }
        if(p.activity==Activity.Nut&&before>1.6f&&p.wait<=1.6f)p.Delight();
    }
    public void ToggleLantern(){
        lightsOff=!lightsOff;surprise=.9f;
        if(pets.Count>0)Say(pets[0],Line.Lantern);
    }
    void InviteForest(float x,float y,Activity act){
        var p=Available(x,y);
        if(p==null)foreach(var candidate in pets){
            if(candidate==held||candidate.activity==Activity.Friend)continue;
            p=candidate;StopActivity(p);break;
        }
        if(p!=null)SendTo(p,act,x,y);
    }
    public void DropNut(float x){
        nutX=x<225?99:351;nutTime=3.8f;
        InviteForest(nutX,302,Activity.Nut);
    }
    public void Chase(float x,float y){
        glowX=x;glowY=y;glowTime=4;
        float tx=Math.Max(89,Math.Min(361,x)),ty=Math.Max(280,Math.Min(520,y));
        InviteForest(tx-35,ty,Activity.Glow);Invite(tx+35,ty,Activity.Glow);
    }
    public enum SkyEvent { FirstVisit, Guests, Meteors, Gravity, Parcel }
    public SkyEvent skyEvent;
    public bool hasVisitor,visitorHeld,previewEvent;
    public static SkyEvent PickSkyEvent(int roll)=>roll<40?SkyEvent.Guests:
        roll<70?SkyEvent.Meteors:roll<90?SkyEvent.Gravity:SkyEvent.Parcel;
    public void StartRoomEvent(bool preview=false){
        if((!camp&&!ocean&&!space)||held!=null||visitorHeld||pets.Count==0)return;
        previewEvent=preview;
        skyEvent=space&&hasVisitor?PickSkyEvent(chatter.Next(100)):SkyEvent.FirstVisit;
        eventTime=8;wish=chatter.Next(6);speaker=null;nextRain=Roll(60,110);
    }
    void EndRoomEvent(){eventTime=0;speaker=null;quiet=2;}
    bool SpecialStep(float dt){
        if(camp)campTime+=dt;
        if(eventTime<=0){
            nextRain-=dt;
            if(nextRain<=0&&held==null)StartRoomEvent();
        }
        if(eventTime>0){
            float old=eventTime;eventTime-=dt;
            if(eventTime<=0){EndRoomEvent();return true;}
            speechTime-=dt;
            if(speechTime<=0)speaker=null;
            if(old>6.7f&&eventTime<=6.7f||old>4.1f&&eventTime<=4.1f){
                if(eventTime<5)wish=(wish+1+chatter.Next(5))%6;
                Say(pets[chatter.Next(pets.Count)],space?Line.Visitor:ocean?Line.Whale:Line.Wish);
            }
            return true;
        }
        if(space){SpaceStep(dt);return false;}
        if(ocean){SeaStep(dt);return false;}
        surprise=Math.Max(0,surprise-dt);
        glowTime=Math.Max(0,glowTime-dt);nutTime=Math.Max(0,nutTime-dt);
        if(gift>0&&gift<=dt&&receiver!=null)receiver.Delight();
        nextVisit-=dt;
        if(nextVisit<=0&&held==null){
            nextVisit=Roll(6,10);
            switch(rng.Next(4)){
                case 0:Invite(rng.Next(2)==0?166:286,217,Activity.Roast);break;
                case 1:Invite(rng.Next(2)==0?61:357,208,Activity.Tent);break;
                case 2:Invite(rng.Next(2)==0?51:113,220,Activity.Log);break;
                default:if(Available(225,350)!=null)Chase(Roll(100,350),Roll(300,480));break;
            }
        }
        return false;
    }
    public void PushSwing(){
        if(rider==null){Invite(65,211,Activity.Swing);return;}
        boost=2.6f;rider.wait=Math.Max(4,rider.wait);rider.Delight();Say(rider,Line.Higher);
    }
    void ShareTreat(Pet p,Pet q){
        giver=p;receiver=q;gift=1;
        StartActivity(p,Activity.Friend,false);StartActivity(q,Activity.Friend,false);
        p.wait=q.wait=2.5f;p.Delight();Say(p,space?Line.Stardust:ocean?Line.Pearl:camp?Line.Share:Line.Flower);
    }
    public void ShakeTree(float x,bool storm=false){
        rain=4;rainX=x;blossomStorm=storm;
        if(storm){
            foreach(var p in pets)if(p!=held){p.Delight();p.blossom=3;}
            if(pets.Count>0)Say(pets[0],Line.Shower);
        }else{
            float cx=x<225?118:330;
            Invite(cx,266,Activity.Catch);Invite(cx+(x<225?70:-70),229,Activity.Catch);
        }
    }
    public float DuckX(int i)=>225+69*(float)Math.Sin(duckPhase)+(i==0?-19:19);
    public float DuckY(int i)=>166-i*10+2*(float)Math.Sin(duckPhase*6+i);
    void PicnicStep(float dt){
        if(gift>0&&gift<=dt&&receiver!=null){receiver.Delight();receiver.blossom=3;}
        duckPhase+=dt*(duckRush>0?2.4f:.48f);
        duckRush=Math.Max(0,duckRush-dt);rain=Math.Max(0,rain-dt);
        nextRain-=dt;nextVisit-=dt;
        if(nextRain<=0&&held==null){ShakeTree(225,true);nextRain=Roll(60,110);}
        if(nextVisit<=0){
            nextVisit=Roll(5,9);
            switch(rng.Next(4)){
                case 0:if(rider==null)Invite(65,211,Activity.Swing);break;
                case 1:Invite(224,213,Activity.Pond);break;
                case 2:InvitePicnic();break;
                default:Invite(Roll(115,335),254,Activity.Catch);break;
            }
        }
    }
    public Activity Target(float x,float y){
        if(x<0||x>450||y<0||y>600)return Activity.None;
        if(space){
            if(y<198)return x<120?Activity.Moon:x>324?Activity.Launch:Activity.Orbit;
            return Nearest(x,y,held)!=null?Activity.Friend:Activity.Float;
        }
        if(ocean){
            if(y<105&&(x<88||x>362))return Activity.Dance;
            if(y<148&&(x<88||x>362))return Activity.Float;
            if(y>=95&&y<=199&&x>=149&&x<=307)return Activity.Crown;
            if(y>=148&&y<=210&&(x<120||x>330))return Activity.Shell;
            if(y<118)return Activity.Fish;
            if(Nearest(x,y,held)!=null)return Activity.Friend;
            return Activity.Float;
        }
        if(camp){
            var friend=Nearest(x,y,held);
            if(friend!=null&&!Anchored(friend))return Activity.Friend;
            if(y>=89&&y<=198&& (x<166||x>309))return Activity.Tent;
            if(x>=169&&x<=287&&y>=112&&y<=212)return Activity.Roast;
            if(x<152&&y>=207&&y<=269)return Activity.Log;
            return friend!=null?Activity.Friend:Activity.None;
        }
        if(x<126&&y>=102&&y<=253)return Activity.Swing;
        if(x>=126&&x<=322&&y>=115&&y<=217)return Activity.Pond;
        if(y<=205)return Activity.Catch;
        if(Nearest(x,y,held)!=null)return Activity.Friend;
        if(x>=58&&x<=391&&y>=282&&y<=532||x>335&&y<260)return Activity.Picnic;
        return Activity.None;
    }
    public void PickUp(Pet p){
        if((!picnic&&!camp&&!ocean&&!space)||eventTime>0||p==null)return;
        StopActivity(p);held=focus=p;speaker=null;p.smile=p.heart=0;
        if(giver==p||receiver==p)gift=0;
    }
    public void Release(float x,float y){
        var p=held;if(p==null)return;
        var action=Target(x,y);held=null;
        if(x<0||x>450||y<0||y>600)return;
        p.x=Math.Max(39,Math.Min(411,x));p.y=Math.Max(207,Math.Min(553,y));
        if(action==Activity.Friend){
            var q=Nearest(x,y,p);
            p.x=q.x+(q.x<225?1:-1)*(q.radius+p.radius+3);
            ShareTreat(p,q);
        }else if(action==Activity.None)p.Delight();
        else StartActivity(p,action,true);
    }
}
