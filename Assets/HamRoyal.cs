using UnityEngine;

public partial class HamGame {
    enum Royal { None, Parade, Coronation, Hunt }
    Royal royal;
    const string RoyalDayKey="ham.royalDay";
    const int RoyalReward=30;
    Texture2D royalBare;
    AudioSource march;
    RoomLife.Pet king,guest;
    RoomLife royalVillage;
    int royalNext,royalTaps;
    float tapDeadline,royalWait=65,royalTime,foundTime;
    bool royalPreview,royalPaid;
    Vector2 hidingSpot;
    bool RoyalReady=>HasIntro(10)&&room!=null&&room.eventTime<=0&&room.rain<=0&&
        room.held==null&&!alienTouched&&!alienHeld&&room.gift<=0&&!dreaming;
    bool TryRoyalIdle(){
        if(!RoyalReady||pressed>=0||pressedPet!=null)return false;
#if UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.F10))return BeginRoyal(true);
#endif
        if(Input.GetMouseButton(0)||Input.GetMouseButtonUp(0))return false;
        royalWait-=Mathf.Min(.05f,Time.unscaledDeltaTime);
        return royalWait<=0&&room.speaker==null&&BeginRoyal(false);
    }
    void RoyalTap(int id){
        if(id!=10||!RoyalReady){royalTaps=0;return;}
        if(royalVillage!=room||Time.unscaledTime>tapDeadline)royalTaps=0;
        royalVillage=room;tapDeadline=Time.unscaledTime+1.4f;
        if(++royalTaps>=3)BeginRoyal(false);
    }
    bool BeginRoyal(bool preview){
        king=room.pets.Find(p=>p.id==10);
        if(king==null)return false;
        var others=room.pets.FindAll(p=>p.id!=10);
        royal=(Royal)(1+royalNext);
        if(royal==Royal.Coronation&&others.Count==0)royal=Royal.Hunt;
        royalNext=(int)royal%3;
        guest=others.Count==0?null:others[Random.Range(0,others.Count)];
        royalPreview=preview||Practice;
#if UNITY_EDITOR
        royalPreview|=previewAllHamsters||editorMap.HasValue;
#endif
        royalTime=0;foundTime=-1;royalTaps=0;royalPaid=false;
        pressed=-1;pressedPet=null;room.speaker=null;infoUntil=0;
        if(royal==Royal.Hunt){
            hidingSpot=new Vector2(Random.Range(40,411),Random.Range(110,465));
            if(Mathf.Abs(hidingSpot.x-225)<70&&hidingSpot.y>336)hidingSpot.x=70;
        }else if(royal==Royal.Parade)StartMarch();
        Sound("Crown",.34f);
        return true;
    }
    void StartMarch(){
        if(!march){
            const int rate=24000;
            var data=new float[rate*10];
            int[] notes={60,64,67,72,71,67,64,67,65,69,72,74,72,67,64,60};
            for(int beat=0;beat<40;beat++){
                float pitch=440*Mathf.Pow(2,(notes[beat%16]-69)/12f);
                for(int j=0;j<rate/4;j++){
                    float t=j/(float)rate,phase=2*Mathf.PI*t*pitch;
                    float pluck=Mathf.Min(1,t*120)*Mathf.Exp(-12*t)*Mathf.Min(1,(.25f-t)*60);
                    data[beat*rate/4+j]=pluck*(.26f*Mathf.Sin(phase)+.07f*Mathf.Sin(phase*2)
                        +(beat%2==0?.23f*Mathf.Sin(2*Mathf.PI*110*t):0));
                }
            }
            march=Source();march.clip=AudioClip.Create("Chestnut parade",data.Length,1,rate,false);
            march.clip.SetData(data,0);
        }
        march.volume=musicVol*.007f;march.Play();
    }
    void EndRoyal(){
        if(royal==Royal.None)return;
        if(march)march.Stop();
        royal=Royal.None;king=guest=null;royalWait=165;dreamWait=Mathf.Max(30,dreamWait);
    }
    Vector2 CrownSpot=>new Vector2(hidingSpot.x,RoomTop+hidingSpot.y);
    void UpdateRoyal(){
        royalTime+=Mathf.Min(.05f,Time.unscaledDeltaTime);
        bool tap=Input.GetMouseButtonUp(0);
        if(Input.GetKeyDown(KeyCode.Escape)||tap&&DreamSkip.Contains(pointer)){
            EndRoyal();return;
        }
        if(royal!=Royal.Hunt){
            if(royalTime>=(royal==Royal.Parade?10:8))EndRoyal();
            return;
        }
        if(foundTime>=0){
            if(royalTime-foundTime>2.6f)EndRoyal();
            return;
        }
        if(tap&&Vector2.Distance(CrownSpot,pointer)<=33){
            foundTime=royalTime;Sound("Crown");
            int day=ParcelDay(System.DateTime.UtcNow);
            if(!royalPreview&&!Practice&&day>=quests.day&&day>PlayerPrefs.GetInt(RoyalDayKey,0)){
                PlayerPrefs.SetInt(RoyalDayKey,day);
                GiveCookies(RoyalReward);royalPaid=true;
            }
        }
    }
    void RoyalConfetti(float elapsed){
        if(elapsed<=0)return;
        for(int i=0;i<60;i++){
            float u=elapsed*(.42f+(i%5)*.04f);
            if(u>=1)continue;
            float x=225+(i*83%491-245)*u;
            float y=RoomTop+350-(800+i*131%700)*u*(1-u)+165*u;
            Box(x,y,5,9,i%3==0?0xffd452u:i%3==1?0xff80abu:0x6feadeu,2,1-u);
        }
    }
    void DrawRoyal(){
        float t=royalTime;
        float center=RoomTop+310;
        string title,caption;
        if(royal==Royal.Parade){
            title=HamInfo(10).name+L("의 행진","’s Parade","の行進");
            caption=t<7.6f?L("하나 둘! 내 뒤를 따라와!","One, two! Follow me!","いち、に！ついてきて！"):
                L("다 같이 폴짝!","Everybody jump!","みんなでジャンプ！");
            DrawMarch(center);RoyalConfetti(t-8);
        }else if(royal==Royal.Coronation){
            title=L("오늘은 내가 왕!","King for a Day","今日はぼくが王様！");
            caption=t<2?L("오늘의 왕은 누구일까?","Who gets the crown?","今日の王様はだれ？"):
                HamInfo(guest.id).name+L("에게 왕관을!"," gets the crown!","に王冠を！");
            DrawCoronation(center);RoyalConfetti(t-3);
        }else{
            title=L("왕관을 찾아라!","Find the Crown!","王冠を探そう！");
            caption=DrawHunt(center);
        }
        Box(22,RoomTop+13,278,52,PanelColor,21,.97f);
        Label(29,RoomTop+13,264,52,title,20,InkColor);
        Chip(DreamSkip.x,DreamSkip.y,DreamSkip.width,DreamSkip.height,L("닫기","Close","閉じる"));
        Box(40,RoomTop+516,370,58,PanelColor,22,.97f);
        Label(50,RoomTop+516,350,58,caption,18,InkColor);
    }

    void DrawMarch(float center){
        float t=royalTime,blend=Mathf.SmoothStep(0,1,t/1.4f);
        int n=room.pets.Count+(HasAlien?1:0);
        for(int i=n-1;i>=0;i--){
            var p=i==0?king:i==room.pets.Count?null:room.pets[i-1];
            float a=Mathf.Min(t,7.6f)*.82f-i*2*Mathf.PI/n;
            float hop=t<7.6f?Mathf.Abs(Mathf.Sin(t*4*Mathf.PI-i)) * 6:
                42*Mathf.Sin(Mathf.PI*Mathf.Clamp01((t-7.8f)/.8f));
            float x=Mathf.Lerp(p==null?alienPos.x:p.x,225+174*Mathf.Cos(a),blend);
            float y=Mathf.Lerp(RoomTop+(p==null?alienPos.y:p.y),center+143*Mathf.Sin(a)-hop,blend);
            if(p==null){AlienArt(x,y,25,true);continue;}
            float r=p==king?36:22+p.id*1.1f;
            if(t>=7.6f||!roomWalk)Pic(p.id,x,y,r,0,Bowl.Ball.Face.Happy);
            else{
                bool left=Mathf.Sin(a)>0;
                int frame=(int)(t*8)%4;
                GUI.DrawTextureWithTexCoords(new Rect(x-r,y-r,2*r,2*r),roomWalk,
                    new Rect((frame*160+(left?152:8))/1280f,((10-p.id)*160+8)/1760f,
                    (left?-144:144)/1280f,144/1760f));
            }
        }
    }
    void BareKing(float x,float y){
        if(royalBare)GUI.DrawTexture(new Rect(x-55,y-55,110,110),royalBare);
        else Pic(10,x,y,50);
    }
    void RoyalCrown(float x,float y,float size){
        GUI.DrawTexture(new Rect(x-size/2,y-size/2,size,size),lobbyCrownIcon);
    }
    void DrawCoronation(float center){
        float t=royalTime,u=Mathf.SmoothStep(0,1,(t-.6f)/1.6f)-Mathf.SmoothStep(0,1,(t-6.4f)/1.6f);
        float bow=Mathf.Sin(Mathf.Clamp01((t-2.7f)/1.5f)*Mathf.PI);
        int i=0;
        foreach(var p in room.pets){
            if(p==king||p==guest)continue;
            float a=i++*2*Mathf.PI/(room.pets.Count-2);
            float dx=165*Mathf.Cos(a);
            Pic(p.id,225+dx,center+134*Mathf.Sin(a)+10*bow,27,-Mathf.Sign(dx)*22*bow,
                bow>.4f?Bowl.Ball.Face.Blink:Bowl.Ball.Face.Happy);
        }
        BareKing(165,center+5*Mathf.Sin(t*4));
        if(t>2.3f&&t<6.4f)Label(117,center-65,42,30,"...",22,InkColor);
        Pic(guest.id,278,center,42,0,Bowl.Ball.Face.Happy);
        RoyalCrown(165+113*u,center-40-68*Mathf.Sin(u*Mathf.PI),47);
    }
    string DrawHunt(float center){
        foreach(var p in room.pets)if(p!=king)Pic(p.id,p.x,RoomTop+p.y,p.radius);
        BareKing(225,center+110);
        Vector2 spot=CrownSpot;
        if(foundTime<0){
            Label(245,center+42,54,32,"Zzz",20,InkColor);
            RoyalCrown(spot.x,spot.y,34);
            if(royalTime>5)Glint(spot.x+12,spot.y-13,10+5*Mathf.Sin(royalTime*5));
            return L("낮잠 자다 잃어버린 왕관을 톡!","Tap the missing crown!","なくした王冠をタップ！");
        }
        float elapsed=royalTime-foundTime;
        float u=Mathf.SmoothStep(0,1,elapsed/.8f);
        RoyalCrown(Mathf.Lerp(spot.x,225,u),Mathf.Lerp(spot.y,center+70,u)-60*Mathf.Sin(u*Mathf.PI),34+14*u);
        RoyalConfetti(elapsed-.65f);
        if(royalPreview)return L("찾았다! (미리보기)","Found it! (Preview)","見つけた！（プレビュー）");
        return royalPaid?L("고마워! 햄찌쿠키 +30","Thank you! +30 cookies","ありがとう！クッキー +30"):
            L("고마워! 보상은 하루 한 번이야","Thanks! One reward per day","ありがとう！ごほうびは1日1回だよ");
    }
}
