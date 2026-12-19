using UnityEngine;

public partial class HamGame {
    const float DreamLength=12f;
    bool dreaming;
    float dreamTime,dreamWait=90,duetUntil;
    int duetFirst=-1;
    RoomLife duetVillage;
    AudioSource dreamMusic;
    AudioClip lullaby;
    readonly Bowl.Ball sleepyPuff=new Bowl.Ball(8,0,0),singingHalo=new Bowl.Ball(9,0,0);
    Rect DreamSkip=>new Rect(315,RoomTop+15,116,46);
    bool CanDream=>HasIntro(8)&&HasIntro(9)&&room!=null&&room.eventTime<=0&&
        room.rain<=0&&room.held==null&&!alienTouched&&!alienHeld&&room.gift<=0;

    bool TryDreamIdle(){
        if(!CanDream||pressed>=0||pressedPet!=null)return false;
#if UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.F9)){BeginDream();return true;}
#endif
        if(Input.GetMouseButton(0)||Input.GetMouseButtonUp(0))return false;
        dreamWait-=Mathf.Min(.05f,Time.unscaledDeltaTime);
        if(dreamWait>0||room.speaker!=null)return false;
        BeginDream();return true;
    }
    void DreamTap(int id){
        if(id!=8&&id!=9){duetFirst=-1;return;}
        if(id==9&&soundVol>0){
            PrepareHarp();
            var chordVoice=voices[voice++%voices.Length];
            chordVoice.Stop();chordVoice.pitch=1;chordVoice.volume=soundVol*.006f;
            chordVoice.clip=harpChord;chordVoice.Play();
        }
        if(!CanDream)return;
        if(duetVillage==room&&duetFirst==17-id&&Time.unscaledTime<duetUntil){
            BeginDream();return;
        }
        duetFirst=id;duetVillage=room;duetUntil=Time.unscaledTime+6;
    }
    void BeginDream(){
        dreaming=true;dreamTime=0;duetFirst=-1;duetVillage=null;
        pressed=-1;pressedPet=null;infoUntil=0;room.speaker=null;
        PrepareHarp();
        dreamMusic.volume=musicVol*.007f;
        dreamMusic.Play();
    }
    void UpdateDream(){
        dreamTime+=Mathf.Min(.05f,Time.unscaledDeltaTime);
        if(dreamTime>=DreamLength||Input.GetKeyDown(KeyCode.Escape)||
            (Input.GetMouseButtonUp(0)&&DreamSkip.Contains(pointer))){
            dreaming=false;dreamWait=150;
            dreamMusic.Stop();infoUntil=0;
        }
    }
    AudioClip harpChord;
    void PrepareHarp(){
        if(dreamMusic)return;
        const int hz=24000;
        var samples=new float[hz*12];
        void Pluck(float start,int midi,float gain){
            int offset=Mathf.RoundToInt(hz*start);
            float omega=2*Mathf.PI*440*Mathf.Pow(2,(midi-69)/12f);
            for(int i=0;i<hz*2&&i+offset<samples.Length;i++){
                float t=(float)i/hz;
                float envelope=Mathf.Min(1,t*60)*Mathf.Exp(-3*t)*Mathf.Clamp01((2-t)*10);
                samples[offset+i]+=gain*envelope*(Mathf.Sin(omega*t)+.23f*Mathf.Sin(2*omega*t)+.07f*Mathf.Sin(3*omega*t));
            }
        }
        Pluck(0,72,.3f);Pluck(.1f,76,.27f);Pluck(.2f,79,.25f);
        harpChord=AudioClip.Create("Halo chord",hz*2,1,hz,false);
        var chord=new float[hz*2];System.Array.Copy(samples,chord,chord.Length);harpChord.SetData(chord,0);
        int[] melody={76,79,83,81,79,76,74,72,76,79,84,83,79,76,74,72};
        int[] bass={48,53,57,55,48};
        for(int i=0;i<melody.Length;i++)Pluck(1.1f+i*.59f,melody[i],.28f);
        for(int i=0;i<bass.Length;i++){
            Pluck(.6f+i*2.3f,bass[i],.23f);
            Pluck(1.25f+i*2.3f,bass[i]+7,.17f);
        }
        lullaby=AudioClip.Create("Sweet dreams",samples.Length,1,hz,false);
        lullaby.SetData(samples,0);
        dreamMusic=Source();dreamMusic.clip=lullaby;
    }
    void DreamFeathers(float x,float y,float r,float u){
        var original=GUI.matrix;
        for(int i=0;i<5;i++){
            float dx=(i-2)*r*(.45f+.35f*u);
            float dy=r*(1.6f*u*u-.95f-.18f*(i%2));
            GUI.matrix=original*Matrix4x4.TRS(new Vector3(x+dx+5*Mathf.Sin(8*u+i),y+dy),Quaternion.Euler(0,0,38*Mathf.Cos(i+6*u)),Vector3.one);
            Box(-4,-10,8,17,0xffde70,4,1-u);
            Box(-1,-6,2,17,white,1,1-u);
            Box(0,-6,6,4,0xfff1ac,2,1-u);
        }
        GUI.matrix=original;
    }
    void DrawDream(){
        float t=dreamTime;
        float FadeIn(float start,float span)=>Mathf.SmoothStep(0,1,(t-start)/span);
        float night=FadeIn(0,2)*(1-FadeIn(10,2));
        float mid=RoomTop+325;
        var screen=FullScreenRect;
        Box(screen.x,screen.y,screen.width,screen.height,0x151240,0,.68f*night);
        for(int i=0;i<52;i++){
            float size=(2.8f+1.9f*Mathf.Sin(t*2+i*13))*night;
            Glint(12+i*107%425,RoomTop+10+i*73%555,size);
        }
        Label(30,RoomTop+71,390,50,L("달콤한 꿈","Sweet dreams","あまい夢"),29,white);
        Chip(DreamSkip.x,DreamSkip.y,DreamSkip.width,DreamSkip.height,L("건너뛰기","Skip","スキップ"));
        float together=FadeIn(.2f,2.3f)*(1-FadeIn(10,2));
        float puffX=225,puffY=mid+17,haloX=225,haloY=mid-87+5*Mathf.Sin(t*2);
        int seat=0;
        foreach(var p in room.pets){
            if(p.id==8||p.id==9){
                if(p.id==8){
                    puffX=Mathf.Lerp(p.x,puffX,together);
                    puffY=Mathf.Lerp(RoomTop+p.y-p.lift,puffY,together);
                }else{
                    haloX=Mathf.Lerp(p.x,haloX,together);
                    haloY=Mathf.Lerp(RoomTop+p.y-p.lift,haloY,together);
                }
                continue;
            }
            int side=seat%2==0?-1:1;
            float x=seat<6?225+side*(seat<2?90:165):225+(seat-7)*84;
            float y=mid+(seat<2?24:seat<4?-35:seat<6?56:109);
            float u=FadeIn(.55f+seat*.17f,1.8f)*(1-FadeIn(10,2));
            x=Mathf.Lerp(p.x,x,u);y=Mathf.Lerp(RoomTop+p.y-p.lift,y,u);
            bool asleep=t>2.5f+seat*.35f&&t<10.4f;
            Pic(p.id,x,y,p.radius+u*(4+Mathf.Sin(t*3+seat)),asleep?-side*11:0,
                asleep?Bowl.Ball.Face.Blink:Bowl.Ball.Face.Open);
            if(asleep)Label(x-13,y-58+4*Mathf.Sin(3*t+seat),32,22,"Zz",15,white);
            seat++;
        }
        if(HasAlien)AlienArt(Mathf.Lerp(alienPos.x,337,together),Mathf.Lerp(RoomTop+alienPos.y,mid-116,together),26,true);
        sleepyPuff.gesture=night;
        singingHalo.gesture=.5f+.5f*Mathf.Sin(t*8);
        Pic(8,puffX,puffY,32+16*together,0,Bowl.Ball.Face.Open,0,sleepyPuff);
        Pic(9,haloX,haloY,32+11*together,4*Mathf.Sin(t*2),Bowl.Ball.Face.Open,0,singingHalo);
        for(int i=0;i<16;i++){
            float u=Mathf.Repeat(t*.55f+i*.37f,1);
            Glint(haloX+Mathf.Sin(i*9)*u*180,haloY+26+165*u,7*night*Mathf.Sin(u*Mathf.PI));
        }
        string line=t<3?L("내 옆에 기대도 돼!","Come snuggle up!","そばにおいで！"):
            t<6?L("오늘은 별빛 자장가야.","A lullaby of starlight.","今夜は星の子守歌だよ。"):
            t<10?L("쉿… 다들 잠들었어.","Shh… everyone's asleep.","しーっ、みんな寝ちゃった。"):
            L("좋은 꿈 꿨어?","Sweet dreams?","いい夢見た？");
        Box(58,RoomTop+488,334,74,PanelColor,23,.97f);
        Label(66,RoomTop+492,318,26,HamInfo(t<3||t>=6&&t<10?8:9).name,15,AccentColor);
        Label(66,RoomTop+517,318,38,line,18,InkColor);
    }
}
