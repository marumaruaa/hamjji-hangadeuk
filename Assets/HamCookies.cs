using UnityEngine;

public partial class HamGame {
    const string WalletKey="ham.cookies",PetKey="ham.petName.";
    int cookies,namedMask;
    bool cookieHelp,petNaming,giftPending;
    const int WelcomeCookies=100;
    Rect GiftButton=>new Rect(88,506,274,59);
    string CookieTitle=>L("햄찌쿠키","Hammy Cookies","ハムクッキー");
    void GiftInput(){
        bool inside=GiftButton.Contains(pointer);
        if(Input.GetMouseButtonDown(0))pressed=inside?0:-1;
        if(!Input.GetMouseButtonUp(0))return;
        bool claim=inside&&pressed==0;
        pressed=-1;
        if(!claim||!giftPending)return;
        // The wallet itself is the receipt, including a balance of zero.
        if(!PlayerPrefs.HasKey(WalletKey))GiveCookies(WelcomeCookies);
        giftPending=false;
        Sound("Tap",.34f);
    }
    void DrawWelcomeGift(){
        DrawLobby();
        Box(-600,-600,1800,2000,0x291933,0,.55f);
        Box(34,208,382,397,OutlineColor,34);
        Box(38,212,374,389,PanelColor,30);
        Pic(0,225,204,57,0,Bowl.Ball.Face.Happy);
        Glint(142,203,11);Glint(309,181,15);
        Label(50,268,350,46,L("집사님을 위한 첫 선물!","A welcome gift for you!","飼い主さんへ、最初のプレゼント！"),23,InkColor);
        Box(69,328,312,100,CardColor,23);
        CookieIcon(124,378,36);
        Label(171,334,196,43,CookieTitle,20,InkColor);
        Label(171,374,196,43,"+ "+WelcomeCookies,25,AccentColor);
        Label(48,440,354,44,L("햄찌들과 즐거운 추억을 만들어 보세요!","Make happy memories with your hammies!","ハムたちと楽しい思い出を作ろう！"),16,InkColor);
        var b=GiftButton;
        Chip(b.x,b.y+(pressed==0?3:0),b.width,b.height,L("선물 받기","Claim gift","受け取る"),true);
    }
    string petDraft="";
    float cookieNotice;
    readonly string[] petNames=new string[IntroCount];
    Rect ProfileCookies=>new Rect(242,33,160,44);
    Rect PetEdit=>new Rect(263,295,119,42);
    bool CanNamePet=>introId>=0&&(profile.mask&(1<<introId))!=0&&!Practice;
    int PetPrice=>(namedMask&(1<<introId))==0?0:100;
    bool ValidPet=>names.Check(petDraft,true)==NicknameFilter.Result.Allowed;
    bool ChangedPet=>petDraft!=HamInfo(introId).name&&petDraft!=DefaultHam(introId).name;
    void InitCookies(){
        giftPending=!PlayerPrefs.HasKey(WalletKey);
        cookies=Mathf.Max(0,PlayerPrefs.GetInt(WalletKey,0));
        namedMask=PlayerPrefs.GetInt("ham.named");
        for(int i=0;i<IntroCount;i++){
            var s=PlayerPrefs.GetString(PetKey+i);
            if(names.Check(s,true)==NicknameFilter.Result.Allowed)petNames[i]=s;
        }
    }
    void GiveCookies(int amount){
        if(Practice||amount<=0)return;
        cookies=(int)System.Math.Min(int.MaxValue,(long)cookies+amount);
        PlayerPrefs.SetInt(WalletKey,cookies);
        PlayerPrefs.Save();
    }
    void StepCookieRoom(){
        float rain=room.rain,visit=room.eventTime;
        room.Step(Mathf.Min(.05f,Time.deltaTime));
        // F5 starts the event before Step, so only natural starts qualify.
        if(Practice||CurrentMap==Theme.Home||!(Garden?room.blossomStorm&&room.rain>rain:room.eventTime>visit))return;
#if UNITY_EDITOR
        if(editorMap.HasValue||previewAllHamsters)return;
#endif
        string key="ham.cookieEvent."+(int)CurrentMap;
        if(PlayerPrefs.HasKey(key))return;
        PlayerPrefs.SetInt(key,1);
        GiveCookies(50);
        cookieNotice=Time.unscaledTime+3;
    }
    void CookieIcon(float x,float y,float r){
        const uint crust=0x834626,dough=0xffcc80,choc=0x542c27;
        void Oval(float u,float v,float w,float h,uint color)=>
            Box(x+(u-w)*r,y+(v-h)*r,2*w*r,2*h*r,color,Mathf.Min(w,h)*r);
        void Dot(float u,float v,float a,uint color)=>Oval(u,v,a,a,color);
        for(int d=-1;d<=1;d+=2){
            Dot(.64f*d,-.53f,.35f,crust);
            Dot(.64f*d,-.54f,.27f,dough);
            Dot(.64f*d,-.52f,.17f,0xf59a85);
        }
        Oval(0,.10f,1,.84f,crust);
        Oval(0,.10f,.92f,.76f,0xd78a4a);
        Oval(0,.035f,.91f,.69f,0xffe2a3);
        Oval(0,.08f,.88f,.64f,dough);
        // Cream icing on the cheeks, a cocoa smile and a few baked crumbs.
        Oval(0,.36f,.69f,.34f,0xfff2d2);
        for(int d=-1;d<=1;d+=2){
            Oval(.61f*d,.24f,.17f,.105f,0xff948b);
            Oval(.365f*d,.055f,.119f,.15f,choc);
            Dot(.365f*d-.032f,.002f,.045f,white);
            Dot(.105f*d,.334f,.112f,choc);
            Dot(.105f*d,.29f,.10f,0xfff2d2);
        }
        Oval(0,.224f,.108f,.073f,choc);
        Dot(-.21f,-.375f,.083f,0xb4693e);
        Dot(.035f,-.285f,.063f,0xc97e43);
        Dot(.28f,-.414f,.048f,0xb4693e);
        if(r>=25){Glint(x-r*.99f,y+r*.35f,r*.22f);Glint(x+r*.95f,y-r*.76f,r*.27f);}
    }
    void DrawCookies(Rect r,int? displayBalance=null){
        Box(r.x,r.y,r.width,r.height,PanelColor,21);
        Box(r.x+3,r.y+3,r.width-6,r.height-6,CardColor,19);
        CookieIcon(r.x+24,r.center.y,18);
        Label(r.x+44,r.y,r.width-51,r.height,(displayBalance??cookies).ToString("N0"),17,InkColor);
    }
    void CookieToast(){
        Box(93,135,264,45,PanelColor,20);
        CookieIcon(118,157,15);
        Label(140,135,206,45,L("히든 이벤트 +50","Hidden event +50","隠しイベント +50"),16,InkColor);
    }
    void CookieInput(){
        if(Input.GetKeyDown(KeyCode.Escape)){cookieHelp=petNaming=false;return;}
        if(!Input.GetMouseButtonUp(0))return;
        if(cookieHelp){
            if(new Rect(110,515,230,54).Contains(pointer))cookieHelp=false;
            return;
        }
        if(new Rect(65,474,150,54).Contains(pointer)||!CanNamePet){petNaming=false;return;}
        if(new Rect(70,402,310,50).Contains(pointer)&&petNames[introId]!=null){
            PlayerPrefs.DeleteKey(PetKey+introId);
            petNames[introId]=null;
        }else if(new Rect(235,474,150,54).Contains(pointer)&&ValidPet&&ChangedPet&&cookies>=PetPrice){
            cookies-=PetPrice;
            namedMask|=1<<introId;
            petNames[introId]=petDraft;
            PlayerPrefs.SetString(PetKey+introId,petDraft);
            PlayerPrefs.SetInt("ham.named",namedMask);
            PlayerPrefs.SetInt(WalletKey,cookies);
        }else return;
        PlayerPrefs.Save();petNaming=false;heartStart=Time.unscaledTime;Sound("Tap");
    }
    void DrawCookiePanel(){
        bool paint=Event.current.type==EventType.Repaint;
        if(paint){
            if(petNaming)DrawIntro();
            else if(ranks)DrawRanks();else DrawLobby();
            Box(-600,-600,1800,2000,0x22132e,0,.58f);
            Box(39,163,372,427,OutlineColor,32);
            Box(43,167,364,419,PanelColor,29);
            CookieIcon(225,179,35);
            Label(65,220,320,41,CookieTitle+"  "+cookies.ToString("N0"),22,InkColor);
        }
        if(cookieHelp){
            if(!paint)return;
            Pic(0,225,318,43,0,Bowl.Ball.Face.Happy);
            Label(55,371,340,38,L("햄찌들과 놀면서 모으는 쿠키예요.","Earn cookies by playing with your hammies.","ハムと遊んで集めるクッキーだよ。"),16,InkColor);
            Label(55,409,340,38,L("햄찌 이름을 바꿀 때 쓸 수 있어요!","Use them to rename your hammies!","ハムの名前を変えるときに使えるよ！"),16,InkColor);
            Label(55,458,340,34,L("자세한 내용은 도움말의 햄찌쿠키 탭에서!","See Hammy Cookies in the guide for details.","詳しくはヘルプのハムクッキーへ！"),14,AccentColor);
            Chip(110,515,230,54,TBack,true);return;
        }
        if(paint){
            Label(65,264,320,38,L("기본 이름 · ","Default · ","元の名前 · ")+DefaultHam(introId).name,17,InkColor);
            Box(76,308,298,50,CardColor,16);
        }
        var style=new GUIStyle{font=nameFont,fontSize=21,alignment=TextAnchor.MiddleCenter};
        style.normal.textColor=style.focused.textColor=style.hover.textColor=style.active.textColor=C(InkColor);
        petDraft=GUI.TextField(new Rect(76,308,298,50),petDraft,8,style);
        if(!paint)return;
        string hint=!ValidPet?L("사용 가능한 이름 1~8자를 입력해 줘요","Enter an allowed name (1–8 characters)","使える名前を1〜8文字で入力してね"):
            cookies<PetPrice?L("쿠키가 부족해요","Not enough cookies","クッキーが足りないよ"):
            PetPrice==0?L("첫 이름 변경은 무료예요","First rename is free","初回は無料だよ"):L("이름 변경 · 100쿠키","Rename · 100 cookies","名前変更 · 100クッキー");
        Label(60,361,330,36,hint,15,AccentColor);
        if(petNames[introId]!=null)Chip(70,402,310,50,L("기본 이름 복구 · 무료","Restore default · Free","元の名前に戻す · 無料"));
        Chip(65,474,150,54,TCancel);
        Chip(235,474,150,54,PetPrice==0?TSave:L("100쿠키 사용","Use 100","100枚使う"),ValidPet&&ChangedPet&&cookies>=PetPrice);
        Label(60,536,330,32,L("이름은 이 기기에 바로 저장돼요","Saved immediately on this device","この端末にすぐ保存されます"),13,InkColor);
    }
}
