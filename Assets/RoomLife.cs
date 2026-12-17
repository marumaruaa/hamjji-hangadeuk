using System;
using System.Collections.Generic;

// Local room simulation. Its random choices never consume gameplay rolls.
public sealed class RoomLife {
    public enum Facing { Front, Left, Right, Back }
    public enum Line { Personal, Squeak, Chirp, Hello, Tickles, Again, Play, Friend, Share, Awake, Book, Snack }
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
            if(p.body.nap>0||p.facing==Facing.Back)continue;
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
        public bool favorite;
        internal bool introduced;
        public Facing facing;
        public float stride;
        public int frame=>((int)stride)&3;
        public float radius=>24+id*.82f;
        public bool reading=>id==6&&favorite&&wait>0;
        public float lift=>id==9?10+4*(float)Math.Sin(phase*2):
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
        // Keep the heading for the trip so spacing corrections don't flip the sprite.
        float dx=p.tx-p.x,dy=p.ty-p.y;
        p.facing=Math.Abs(dy)>Math.Abs(dx)*.9f
            ?(dy<0?Facing.Back:Facing.Front)
            :(dx<0?Facing.Left:Facing.Right);
    }
    void Greet(){
        if(pets.Count<2)return;
        int start=rng.Next(pets.Count);
        for(int i=0;i<pets.Count;i++){
            var p=pets[(i+start)%pets.Count];
            if(p.smile>0||p.body.nap>0)continue;
            foreach(var q in pets){
                if(q==p||q.body.nap>0||q.smile>0)continue;
                float dx=p.x-q.x,dy=p.y-q.y;
                if(dx*dx+dy*dy>85*85)continue;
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
        gift=Math.Max(0,gift-dt);
        meet-=dt;
        if(meet<=0){Greet();meet=Roll(3,6);}
        foreach(var p in pets){
            p.phase+=dt;p.heart=Math.Max(0,p.heart-dt);p.smile=Math.Max(0,p.smile-dt);
            var b=p.body;b.age+=dt;b.Animate();
            bool moving=p.wait<=0;
            if(!moving){
                p.wait-=dt;
                if(p.wait<=0)Plan(p);
            }else{
                float dx=p.tx-p.x,dy=p.ty-p.y,d=(float)Math.Sqrt(dx*dx+dy*dy);
                p.travel-=dt;
                if(d<2||p.travel<=0){
                    p.facing=Facing.Front;
                    if(d>50)p.favorite=false;
                    p.wait=Roll(1.4f,4)+(p.id==5&&p.favorite?4:0);
                }else{
                    float speed=p.id==1?93:p.id==5?34:52+p.id;
                    float step=Math.Min(1,dt*speed/d);
                    p.stride=(p.stride+d*step/6f)%4;
                    p.x+=dx*step;p.y+=dy*step;
                }
            }
            p.walking+=((moving?1:0)-p.walking)*Math.Min(1,dt*14);
            float pulse=.5f-.5f*(float)Math.Cos(p.phase*6);
            b.nap=p.id==5&&p.favorite&&!moving&&p.smile<=0?p.phase:0;
            b.gesture=0;
            switch(p.id){
                case 0: case 1: case 7:b.gesture=pulse*(moving?1:.45f);break;
                case 2: case 6: case 10:b.gesture=Math.Max(0,1-Math.Abs(p.phase%4-2)*3);break;
                case 3: case 8:b.gesture=p.smile>0?1:0;break;
                case 4:b.gesture=!moving&&p.favorite?pulse:0;break;
                case 9:b.gesture=pulse;break;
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
                p.x+=dx;p.y+=dy;q.x-=dx;q.y-=dy;
            }
        }
        foreach(var p in pets){
            p.x=Math.Max(39,Math.Min(411,p.x));p.y=Math.Max(207,Math.Min(553,p.y));
        }
        Talk(dt);
    }
    public bool Tap(float x,float y){
        Pet hit=null;
        float nearest=float.MaxValue;
        foreach(var p in pets){
            float dx=x-p.x,dy=y-p.y+p.lift,d=dx*dx+dy*dy;
            if(d<nearest&&d<(p.radius+7)*(p.radius+7)){hit=p;nearest=d;}
        }
        if(hit==null)return false;
        Line reply=hit.body.nap>0?Line.Awake:hit==focus&&speaker==hit?Line.Again:
            !hit.introduced?Line.Personal:
            chatter.Next(3)==0?Line.Hello:chatter.Next(2)==0?Line.Tickles:Line.Personal;
        if(reply==Line.Personal)hit.introduced=true;
        focus=hit;hit.Delight();Say(hit,reply);return true;
    }
}
