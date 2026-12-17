using System;
class CheckRoom {
    static void Check(bool ok){if(!ok)throw new Exception("Room test failed");}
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
        Console.WriteLine("PASS 1024 unlock combinations, tap, hearts, walking, bounds, rest and greetings at 30/60/120 fps");
    }
}
