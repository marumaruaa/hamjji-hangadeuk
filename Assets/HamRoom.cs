using UnityEngine;

public partial class HamGame {
    RoomLife room;
    Texture2D roomArt,roomWalk;
    const float RoomTop=86;
    string RoomTitle=>L("햄찌의 하루","Hammy House","ハムの一日");
    void OpenRoom(){
        roomArt=Resources.Load<Texture2D>(Camp?"CampRoom":Garden?"GardenRoom":"HamRoom");
        if(!roomWalk)roomWalk=Resources.Load<Texture2D>("RoomWalk");
        room=new RoomLife(profile.mask,System.Environment.TickCount);
        Sound("Tap");
    }
    void RoomInput(){
        bool tap=Input.GetMouseButtonUp(0);
        if(Input.GetKeyDown(KeyCode.Escape)||(tap&&new Rect(12,17,100,54).Contains(pointer))){
            room=null;Sound("Tap");return;
        }
        room.Step(Mathf.Min(.05f,Time.deltaTime));
        if(tap&&room.Tap(pointer.x,pointer.y-RoomTop))
            Sound("Squeak",.28f,1.16f-.03f*room.focus.id);
    }
    void RoomHeart(float x,float y,float time){
        float size=Mathf.Clamp01(time*4)*Mathf.Clamp01((1.12f-time)*8);
        var old=GUI.matrix;
        GUI.matrix=old*Matrix4x4.TRS(new Vector3(x,y+time*23-24),Quaternion.identity,new Vector3(size,size,1));
        Box(-10,-8,12,12,0xf45368,6);Box(-2,-8,12,12,0xf45368,6);
        Box(-7,-6,3,3,white,1.5f);
        GUI.matrix*=Matrix4x4.Rotate(Quaternion.Euler(0,0,45));
        Box(-6,-6,12,12,0xf45368,1);
        GUI.matrix=old;
    }
    string RoomWords()=>room.line switch {
        RoomLife.Line.Squeak=>L("찍찍!","Squeak!","ちゅっちゅ！"),
        RoomLife.Line.Chirp=>L("뽀짝뽀짝~","Pitter-pat!","とことこ♪"),
        RoomLife.Line.Hello=>L("찍! 안녕!","Hi there!","やっほー！"),
        RoomLife.Line.Tickles=>L("간지러워!","That tickles!","くすぐったい！"),
        RoomLife.Line.Again=>L("한 번 더!","Again!","もう一回！"),
        RoomLife.Line.Play=>L("같이 놀자!","Let's play!","遊ぼうよ！"),
        RoomLife.Line.Friend=>L("반가워, 찍!","Hi, buddy!","会えたね！"),
        RoomLife.Line.Share=>L("하나 줄게!","For you!","どうぞ！"),
        RoomLife.Line.Awake=>L("으응… 아침이야?","Morning…?","もう朝…？"),
        RoomLife.Line.Book=>L("다음 장은…","Next page…","次のページは…"),
        RoomLife.Line.Snack=>L("오물오물","Nom nom!","もぐもぐ"),
        _=>room.speaker.id switch {
            0=>L("쑥쑥 자랄래!","Grow, sprout!","大きくなあれ！"),
            1=>L("무슨 소리지?","What's that?","何の音？"),
            2=>L("메롱~","Gotcha!","べーっ！"),
            3=>L("헤헤… 부끄러워","I'm shy…","照れちゃう…"),
            4=>L("씨앗 더 없어?","More seeds?","種、ある？"),
            5=>L("딱 5분만…","Five more…","あと5分…"),
            6=>L("아하, 그렇구나!","Aha! I see!","なるほど！"),
            7=>L("리본 어때?","Like my bow?","リボンどう？"),
            8=>L("폭신폭신해~","So fluffy!","ふわふわ〜"),
            9=>L("구름 타러 갈까?","Cloud ride?","雲に乗る？"),
            _=>L("짐은 배고프다!","A royal snack!","王様は腹ぺこ！")
        }
    };
    void DrawSpeech(){
        var p=room.speaker;
        if(p==null)return;
        string words=RoomWords();
        float w=Mathf.Clamp(24+words.Length*(EN?9:16),72,158);
        var box=room.Bubble(w);
        float x=box.x,y=RoomTop+box.y;
        var old=GUI.color;
        GUI.color=new Color(1,1,1,Mathf.Clamp01(Mathf.Min(room.speechTime,2.1f-room.speechTime)*7));
        Box(x-2,y-2,w+4,39,0xb37753,19);
        Box(x,y,w,34,white,17);
        float tail=Mathf.Clamp(p.x,x+14,x+w-14);
        float bottom=box.y>p.y-p.lift?y:y+34;
        float sign=bottom==y?-1:1;
        for(int i=0;i<2;i++){
            float tx=Mathf.Lerp(tail,p.x,.16f+i*.23f);
            float ty=bottom+sign*(5+i*8);
            float r=5-i*2;
            Box(tx-r-1,ty-r-1,r*2+2,r*2+2,0xb37753,r+1);
            Box(tx-r,ty-r,r*2,r*2,white,r);
        }
        Label(x+7,y,w-14,34,words,15);
        GUI.color=old;
    }
    void DrawRoom(){
        Box(0,0,450,800,white);
        Chip(12,17,100,54,TBack);
        Label(114,12,222,62,RoomTitle,27);
        Box(350,24,85,40,0xffedd3,18);
        Label(350,24,85,40,room.pets.Count+" / "+(Bowl.MaxLevel+1),17);
        GUI.DrawTexture(new Rect(0,RoomTop,450,600),roomArt);
        if(Camp)NightLights(false,true);
        foreach(var pet in room.pets){
            float r=pet.radius;
            Box(pet.x-r*.85f,RoomTop+pet.y+r*.66f,r*1.7f,10,0x864228,5,.17f);
        }
        foreach(var pet in room.pets){
            float y=RoomTop+pet.y-pet.lift;
            var face=pet.smile>0?Bowl.Ball.Face.Happy:pet.body.Eyes;
            float tilt=pet.walking*5*Mathf.Sin(pet.phase*7);
            if(pet.facing==RoomLife.Facing.Front||!roomWalk)
                Pic(pet.id,pet.x,y,pet.radius,tilt,face,0,pet.body);
            else{
                int column=pet.frame+(pet.facing==RoomLife.Facing.Back?4:0);
                bool leftward=pet.facing==RoomLife.Facing.Left;
                float r=pet.radius*1.1f;
                // 160px tiles with an 8px gutter. Mirror the right-facing walk for left.
                var uv=new Rect((column*160+(leftward?152:8))/1280f,
                    ((10-pet.id)*160+8)/1760f,(leftward?-144:144)/1280f,144/1760f);
                GUI.DrawTextureWithTexCoords(new Rect(pet.x-r,y-r,2*r,2*r),roomWalk,uv);
            }
            if(pet.reading){
                Box(pet.x-17,y+9,34,16,0x337577,4);
                Box(pet.x-15,y+7,14,14,white,3);
                Box(pet.x+1,y+7,14,14,white,3);
                for(int j=0;j<2;j++)for(int k=0;k<2;k++)
                    Box(pet.x-12+j*16,y+11+k*4,8,1.5f,0xc69268);
            }
        }
        if(room.gift>0){
            var a=room.giver;var b=room.receiver;
            float t=1-room.gift;
            Pic(Bowl.Seed,Mathf.Lerp(a.x,b.x,t),RoomTop+Mathf.Lerp(a.y,b.y,t)-32*Mathf.Sin(t*Mathf.PI),10,180*t);
        }
        foreach(var pet in room.pets)if(pet.heart>0)
            RoomHeart(pet.x+(pet==room.speaker?pet.radius:0),RoomTop+pet.y-pet.lift-pet.radius-12,pet.heart);
        DrawSpeech();
        Box(14,699,422,86,0xffedd3,22);
        if(room.focus==null){
            Label(24,702,402,42,L("햄찌를 톡 눌러 인사해 봐요!","Tap a hamster to say hello!","ハムちゃんをタップしてごあいさつ！"),19,berry);
            Label(24,742,402,32,L("새로 만난 햄찌도 여기에 살아요","New hamsters move in as you unlock them.","仲間が増えるとここに引っ越してくるよ"),15);
        }else{
            int id=room.focus.id;
            var info=HamInfo(id);
            Pic(id,59,742,31);
            Label(98,705,324,36,info.name+"  ·  "+LevelText(id+1),19,berry);
            Label(98,741,324,34,info.bio,15);
        }
    }
}
