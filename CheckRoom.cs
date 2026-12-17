using System;
class CheckRoom {
    static void Check(bool ok,[System.Runtime.CompilerServices.CallerLineNumber]int line=0){if(!ok)throw new Exception("Room test failed at "+line);}
    static void Picnic(int fps){
        var r=new RoomLife(2047,42);
        var p=r.pets[0];
        r.PickUp(p);Check(r.held==null);
        r.SetActivities(true);
        r.PickUp(p);r.Release(60,218);
        Check(r.rider==p&&p.activity==RoomLife.Activity.Swing);
        r.PushSwing();
        Check(r.line==RoomLife.Line.Higher);
        for(int i=0;i<fps/2;i++)r.Step(1f/fps);
        Check(Math.Abs(r.swingAngle)>10);
        r.PickUp(p);r.Release(220,155);
        Check(r.rider==null&&p.activity==RoomLife.Activity.Pond&&p.facing==RoomLife.Facing.Back);
        float duck=r.DuckX(0);r.duckRush=1;
        for(int i=0;i<fps/2;i++)r.Step(1f/fps);
        Check(Math.Abs(r.DuckX(0)-duck)>20);
        r.PickUp(p);r.Release(44,55);
        Check(p.activity==RoomLife.Activity.Catch);
        for(int i=0;i<fps*1.2;i++)r.Step(1f/fps);
        Check(p.blossom>0&&p.jump>0);
        var q=r.pets[1];
        r.PickUp(p);r.Release(q.x,q.y-q.lift);
        Check(r.giver==p&&r.receiver==q&&r.gift>0);
        for(int i=0;i<fps*1.1;i++)r.Step(1f/fps);
        Check(q.blossom>0&&q.heart>0);
        r.ShakeTree(45);Check(r.rain>0&&!r.blossomStorm);
        r.ShakeTree(225,true);Check(r.blossomStorm&&r.line==RoomLife.Line.Shower);
        r.PickUp(p);r.SetActivities(false);
        Check(r.held==null&&r.rain==0&&r.gift==0);
        r=new RoomLife(1,47);r.SetActivities(true);p=r.pets[0];
        r.PickUp(p);r.Release(225,410);Check(p.activity==RoomLife.Activity.Picnic);
        r.PickUp(p);r.Release(-1,-1);Check(r.held==null&&p.activity==RoomLife.Activity.None);
        r.ShakeTree(55);
        bool caught=false,storm=false;
        for(int i=0;i<fps*100;i++){
            r.Step(1f/fps);
            caught|=p.blossom>0&&p.activity==RoomLife.Activity.Catch;
            storm|=r.rain>0&&r.blossomStorm;
        }
        Check(caught&&storm);
    }
    static void Camping(int fps){
        var r=new RoomLife(2047,42);r.SetActivities(false,true);
        var p=r.pets[0];var q=r.pets[1];float dt=1f/fps;
        r.PickUp(p);r.Release(66,135);Check(p.activity==RoomLife.Activity.Tent);
        r.PickUp(q);r.Release(110,230);Check(q.activity==RoomLife.Activity.Log);
        var a=r.pets[2];r.PickUp(a);r.Release(226,160);Check(a.activity==RoomLife.Activity.Roast);
        r.ToggleLantern();Check(r.lightsOff&&r.surprise>0);
        r.StartRoomEvent();float wait=a.wait;
        for(int i=0;i<fps*2;i++)r.Step(dt);
        Check(r.eventTime>0&&r.line==RoomLife.Line.Wish&&a.wait==wait);
        for(int i=0;i<fps*7;i++)r.Step(dt);
        Check(r.eventTime==0&&a.wait<wait&&p.y<200);
        r.PickUp(q);r.Release(220,422);r.PickUp(p);r.Release(q.x,q.y);
        Check(r.gift>0&&r.receiver==q&&r.line==RoomLife.Line.Share);
        for(int i=0;i<fps+3;i++)r.Step(dt);
        Check(q.heart>0);
        r.StartRoomEvent();r.SetActivities(true);Check(!r.camp&&!r.lightsOff&&r.eventTime==0&&r.picnic);
        r=new RoomLife(1,3);r.SetActivities(false,true);p=r.pets[0];
        r.DropNut(12);Check(p.destination==RoomLife.Activity.Nut);
        bool nut=false,glow=false,star=false;
        for(int i=0;i<fps*3;i++){r.Step(dt);nut|=p.activity==RoomLife.Activity.Nut;}
        r.Chase(180,350);
        for(int i=0;i<fps*4;i++){r.Step(dt);glow|=p.activity==RoomLife.Activity.Glow&&p.jump>0;}
        for(int i=0;i<fps*95;i++){r.Step(dt);star|=r.eventTime>0;}
        Check(nut&&glow&&star);
        r.SetActivities(false);r.SetActivities(false,true);
        for(int i=0;i<100&&!p.burnt;i++){r.PickUp(p);r.Release(224,178);}
        Check(p.burnt);
        for(int i=0;i<fps*4;i++)r.Step(dt);
        Check(r.line==RoomLife.Line.Burn);
    }
    static void Ocean(int fps){
        var r=new RoomLife(2047,89);r.SetActivities(false,false,true);
        float dt=1f/fps;
        var p=r.pets[0];var q=r.pets[1];
        r.PickUp(p);r.Release(228,150);
        r.PickUp(q);r.Release(374,185);
        Check(p.activity==RoomLife.Activity.Crown&&q.activity==RoomLife.Activity.Shell);
        r.StartRoomEvent();Check(r.eventTime==8);
        for(int i=0;i<fps*2;i++)r.Step(dt);
        Check(r.line==RoomLife.Line.Whale&&p.wait==5&&q.wait==5);
        for(int i=0;i<fps*7;i++)r.Step(dt);
        Check(r.eventTime==0&&p.wait<5&&p.y==151&&q.y==182);
        r.PickUp(p);r.Release(46,68);Check(p.activity==RoomLife.Activity.Dance);
        r.PickUp(q);r.Release(221,68);Check(q.activity==RoomLife.Activity.Fish);
        r.PickUp(p);r.Release(q.x,q.y);
        Check(r.line==RoomLife.Line.Pearl&&r.receiver==q&&r.gift>0);
        for(int i=0;i<fps+2;i++)r.Step(dt);
        Check(q.blossom>0&&q.heart>0);
        r.StartRoomEvent();r.SetActivities(false,true);
        Check(!r.ocean&&r.camp&&r.eventTime==0&&q.blossom==0);
        r=new RoomLife(1,21);r.SetActivities(false,false,true);p=r.pets[0];
        r.SeaTap(24,131);Check(p.activity==RoomLife.Activity.Float);
        for(int i=0;i<fps*2;i++)r.Step(dt);
        Check(p.lift>85);
        r.SeaTap(228,154);Check(p.destination==RoomLife.Activity.Crown);
        bool crown=false,whale=false;
        for(int i=0;i<fps*100;i++){
            r.Step(dt);crown|=p.activity==RoomLife.Activity.Crown;
            whale|=r.eventTime>0&&r.line==RoomLife.Line.Whale;
        }
        Check(crown&&whale);
        r.SetActivities(false);r.StartRoomEvent();Check(r.eventTime==0);
    }
    static void Galaxy(int fps){
        var r=new RoomLife(2047,81);r.SetActivities(false,galaxy:true);
        float dt=1f/fps;
        var a=r.pets[0];var b=r.pets[1];var c=r.pets[2];
        r.PickUp(a);r.Release(226,103);
        r.PickUp(b);r.Release(72,132);
        r.PickUp(c);r.Release(366,142);
        Check(a.activity==RoomLife.Activity.Orbit&&b.activity==RoomLife.Activity.Moon&&c.activity==RoomLife.Activity.Launch);
        for(int i=0;i<fps*3;i++)r.Step(dt);
        Check(c.y-c.lift>=49&&c.y-c.lift<52&&a.lift>150&&b.lift>130);
        r.StartRoomEvent();float remaining=c.wait;
        for(int i=0;i<fps*2;i++)r.Step(dt);
        Check(r.line==RoomLife.Line.Visitor&&c.wait==remaining);
        for(int i=0;i<fps*7;i++)r.Step(dt);
        Check(r.eventTime==0&&c.wait<remaining);
        r.PickUp(b);r.Release(222,330);Check(b.activity==RoomLife.Activity.Float);
        r.PickUp(a);r.Release(b.x,b.y);Check(r.line==RoomLife.Line.Stardust&&r.receiver==b);
        r.StartRoomEvent();r.SetActivities(false,sea:true);
        Check(r.ocean&&!r.space&&r.eventTime==0&&r.gift==0);
        r=new RoomLife(1,12);r.SetActivities(false,galaxy:true);
        r.SpaceTap(365,140);Check(r.pets[0].activity==RoomLife.Activity.Launch);
        bool visitor=false;
        for(int i=0;i<fps*100;i++){r.Step(dt);visitor|=r.eventTime>0&&r.line==RoomLife.Line.Visitor;}
        Check(visitor);
    }
    static void Main(){
        for(int mask=1;mask<2048;mask+=2){
            var room=new RoomLife(mask,42);
            int found=0;
            foreach(var pet in room.pets){
                Check((found&(1<<pet.id))==0);
                found|=1<<pet.id;
                Check(room.Tap(pet.x,pet.y-pet.lift)&&room.focus==pet&&pet.heart>0);
                Check(room.speaker==pet&&room.line==RoomLife.Line.Personal);
                Check(room.Tap(pet.x,pet.y-pet.lift)&&room.line==RoomLife.Line.Again);
            }
            Check(found==mask&&!room.Tap(0,0));
        }
        foreach(int fps in new[]{30,60,120}){
            Picnic(fps);Camping(fps);Ocean(fps);Galaxy(fps);
            var room=new RoomLife(2047,7);
            int walked=0,rested=0,directions=0,steps=0;
            bool nap=false,book=false,social=false,talk=false,quiet=false;
            for(int i=0;i<fps*120;i++){
                room.Step(1f/fps);
                if(room.speaker!=null){
                    talk=true;
                    var box=room.Bubble(184);
                    Check(box.x>=6&&box.x<=260&&box.y>=6&&box.y+34<=593);
                    Check(room.speaker.body.nap==0);
                }else if(talk)quiet=true;
                foreach(var p in room.pets){
                    Check(p.x>=39&&p.x<=411&&p.y>=207&&p.y<=553);
                    if(p.walking>.6f)walked|=1<<p.id;
                    if(p.wait>0)Check(p.facing==RoomLife.Facing.Front);
                    if(p.wait<=0){
                        directions|=1<<(int)p.facing;
                        steps|=1<<p.frame;
                    }
                    if(i>fps*10&&p.wait>0)rested|=1<<p.id;
                    nap|=p.body.nap>0;book|=p.reading;social|=p.heart>0;
                }
            }
            Check(walked==2047&&rested==2047&&nap&&book&&social);
            Check(directions==15&&steps==15&&talk&&quiet);
            foreach(var p in room.pets){
                p.facing=RoomLife.Facing.Back;
                Check(room.Tap(p.x,p.y-p.lift)&&p.facing==RoomLife.Facing.Front);
            }
        }
        Console.WriteLine("PASS galaxy, UFO, ocean, whale, camp, wishes, room, swing, ducks, petals, picnic, flower gifts, storm and map changes at 30/60/120 fps");
    }
}
