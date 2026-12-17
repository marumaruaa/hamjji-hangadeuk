using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using System;
using System.Threading;

public partial class HamGame {
    const string TestRewardIOS="ca-app-pub-3940256099942544/1712485313";
#if UNITY_IOS && HAM_LIVE_ADS && !UNITY_EDITOR
    static string RenameRewardIOS => UnityEngine.Debug.isDebugBuild ? TestRewardIOS : "ca-app-pub-1062652242778232/6202907572";
#else
    const string RenameRewardIOS=TestRewardIOS;
#endif
    bool renaming,showing,initialized,privacyBusy;
    string pendingName,renameMessage="";
    int pendingIcon,attempt;
    float deadline;
    RewardedAd rewardAd;
    SynchronizationContext unityThread;
    const int RenamePrice=500;
#if UNITY_EDITOR
    const string WeekKey="ham.editor.renameAd.weekKst";
#else
    const string WeekKey="ham.renameAd.weekKst";
#endif
    bool choosingRename;
    bool NeedsRename=>draft!=profile.nick&&PlayerPrefs.GetInt("ham.nameSet")!=0;
    static int RenameWeek(DateTime utc){
        var date=utc.AddHours(9).Date;
        var monday=date.AddDays(-(((int)date.DayOfWeek+6)%7));
        return monday.Year*10000+monday.Month*100+monday.Day;
    }
    bool AdAvailable=>PlayerPrefs.GetInt(WeekKey,0)<RenameWeek(DateTime.UtcNow);
    string WeeklyReset=>L("매주 월요일 0시 초기화 (한국 시간)","Resets Mondays at 00:00 KST","毎週月曜 0時にリセット（韓国時間）");
    string AdUsed=>L("이번 주 광고 변경 완료","Weekly ad already used","今週の広告は利用済み");
    string OptionsHint {
        get{
#if UNITY_EDITOR
            return AdAvailable?L("500씨앗 또는 주 1회 광고로 변경","500 seeds or one ad per week","500粒または週1回の広告で変更"):
                L("이번 주 광고 사용 완료 · 500씨앗으로 변경 가능","Ad used · Rename for 500 seeds","今週の広告は利用済み・500粒で変更可能");
#else
            return AdAvailable?L("주 1회 광고를 끝까지 보고 변경","Watch a full ad once a week","週1回、広告を最後まで見て変更"):WeeklyReset;
#endif
        }
    }
    string WatchLabel=>L("광고 보고 변경","Watch & rename","広告を見て変更");
    string RenameHint=>renameMessage!=""?renameMessage:OptionsHint;
    string AdError=>L("광고를 불러오지 못했어요. 다시 시도해 주세요","Ad unavailable. Please try again.","広告を読み込めません。もう一度お試しください");
    void SaveProfile(string nick,int icon){
        if(!Valid(nick))return;
        if(nick!=profile.nick)PlayerPrefs.SetInt("ham.nameSet",1);
        profile.nick=nick;profile.icon=icon;editing=false;
        PlayerPrefs.SetInt("ham.dirty",1);SaveLocal();
        if(Linked)queue=Send(queue,"save","");
        ShowRanks();
    }
    bool PendingValid=>editing&&ranks&&!PreviewOnly&&NeedsRename&&draft==pendingName&&selected==pendingIcon&&Valid(pendingName);
    void OpenRenameChoice(){
        pendingName=draft;pendingIcon=selected;
        choosingRename=true;renameMessage="";pressed=-1;
    }
    static readonly Rect RenameAdButton=new Rect(58,424,334,60);
    static readonly Rect RenameSeedButton=new Rect(58,535,334,60);
    static readonly Rect RenameBack=new Rect(100,686,250,58);
    void DrawRenameChoice(){
        Label(30,61,390,45,L("닉네임 변경","Change nickname","名前の変更"),26,InkColor);
        Pic(pendingIcon,225,178,53);
        Label(30,240,390,42,pendingName,24,AccentColor);
#if UNITY_EDITOR
        DrawProfileSeeds(132,295);
#endif
        Label(32,362,386,42,OptionsHint,17,InkColor);
        void Option(Rect rect,string title,bool active)=>Chip(rect.x,rect.y,rect.width,rect.height,title,active);
        Option(RenameAdButton,AdAvailable?WatchLabel:AdUsed,AdAvailable);
        Label(32,486,386,36,WeeklyReset,15,InkColor);
#if UNITY_EDITOR
        bool enough=seedWallet.balance>=RenamePrice;
        Option(RenameSeedButton,enough?L("500씨앗 쓰고 변경","Spend 500 seeds","500粒で変更"):L("씨앗 부족 · 가상 충전","Not enough · Test top-up","種が不足・仮チャージ"),true);
        Label(30,601,390,38,enough?L("변경 후 ","After change: ","変更後 ")+SeedText(seedWallet.balance-RenamePrice):
            L("더 필요한 씨앗 ","Still needed: ","不足 ")+SeedText(RenamePrice-seedWallet.balance),16,InkColor);
#endif
        Option(RenameBack,TCancel,false);
    }
    void ChoiceInput(bool click,bool escape){
        int hit=RenameBack.Contains(pointer)?0:RenameAdButton.Contains(pointer)&&AdAvailable?1:-1;
#if UNITY_EDITOR
        if(RenameSeedButton.Contains(pointer))hit=2;
#endif
        if(Input.GetMouseButtonDown(0))pressed=hit;
        if(!escape&&!click)return;
        int choice=pressed;pressed=-1;
        if(escape||!PendingValid){choosingRename=false;return;}
        if(choice<0||choice!=hit)return;
        choosingRename=false;
        if(choice==1){StartRename();return;}
#if UNITY_EDITOR
        if(choice==2){
            if(!seedWallet.SpendRename()){choosingRename=true;OpenSeeds(false);return;}
            PlayerPrefs.SetString(TestSeedKey,JsonUtility.ToJson(seedWallet));
            SaveProfile(pendingName,pendingIcon);
        }
#endif
    }
    void StartRename(){
        if(renaming||privacyBusy||!AdAvailable||!PendingValid)return;
        renaming=true;renameMessage="";deadline=Time.realtimeSinceStartup+25;
        int id=++attempt;
        unityThread=SynchronizationContext.Current;
#if UNITY_EDITOR
        // Keep tests deterministic. Never simulate a rewarded impression in a player build.
        showing=true;
#elif UNITY_IOS
        RequestRenameAd(id);
#else
        FinishRename(id,false,L("이 기기에서는 광고를 지원하지 않아요","Ads unavailable on this device.","この端末では広告を利用できません"));
#endif
    }
    void Dispatch(int id,Action action,RewardedAd loaded=null){
        unityThread.Post(_=>{
            if(!this||!renaming||attempt!=id){loaded?.Destroy();return;}
            try{action();}catch(Exception){FinishRename(id,false,AdError);}
        },null);
    }
    void RequestRenameAd(int id){
        try{
            ConsentInformation.Update(new ConsentRequestParameters(),error=>Dispatch(id,()=>{
                if(error!=null){FinishRename(id,false,AdError);return;}
                ConsentForm.LoadAndShowConsentFormIfRequired(err=>Dispatch(id,()=>{
                    if(err!=null||!ConsentInformation.CanRequestAds()){FinishRename(id,false,AdError);return;}
                    if(initialized)LoadRename(id);
                    else MobileAds.Initialize(status=>Dispatch(id,()=>{
                        if(status==null){FinishRename(id,false,AdError);return;}
                        initialized=true;LoadRename(id);
                    }));
                }));
            }));
        }catch(Exception){FinishRename(id,false,AdError);}
    }
    void LoadRename(int id){
        RewardedAd.Load(RenameRewardIOS,new AdRequest(),(ad,error)=>Dispatch(id,()=>{
            rewardAd=ad;
            if(error!=null||ad==null||!ad.CanShowAd()){FinishRename(id,false,AdError);return;}
            int earned=0;
            ad.OnAdFullScreenContentFailed+=e=>Dispatch(id,()=>FinishRename(id,false,AdError));
            ad.OnAdFullScreenContentClosed+=()=>Dispatch(id,()=>FinishRename(id,Volatile.Read(ref earned)==1,""));
            showing=true;
            ad.Show(reward=>Interlocked.Exchange(ref earned,1));
        },ad));
    }
    void FinishRename(int id,bool earned,string reason){
        if(!renaming||attempt!=id)return;
        bool ok=earned&&showing&&PendingValid&&AdAvailable;
        renaming=showing=false;
        rewardAd?.Destroy();rewardAd=null;
        if(ok){
            PlayerPrefs.SetInt(WeekKey,RenameWeek(DateTime.UtcNow));
            SaveProfile(pendingName,pendingIcon);
        }
        else renameMessage=reason!=""?reason:L("닉네임은 그대로예요","Name unchanged.","名前は変更されませんでした");
    }
    void OnDestroy(){attempt++;rewardAd?.Destroy();}
    bool PrivacyRequired {
        get{
#if UNITY_IOS && !UNITY_EDITOR
            return ConsentInformation.PrivacyOptionsRequirementStatus==PrivacyOptionsRequirementStatus.Required;
#else
            return false;
#endif
        }
    }
    void DrawPrivacy(){
        if(PrivacyRequired)Chip(137,661,176,40,L("광고 개인정보","Ad privacy","広告の設定"));
    }
    bool RenameInput(){
        if(privacyBusy)return true;
        bool click=Input.GetMouseButtonUp(0),escape=Input.GetKeyDown(KeyCode.Escape);
        if(choosingRename){ChoiceInput(click,escape);return true;}
        if(!renaming){
            if(editing&&click&&PrivacyRequired&&new Rect(137,661,176,40).Contains(pointer)){
                privacyBusy=true;
                var main=SynchronizationContext.Current;
                ConsentForm.ShowPrivacyOptionsForm(e=>main.Post(_=>{if(this)privacyBusy=false;},null));
                return true;
            }
            if(click||Input.anyKeyDown)renameMessage="";
            return false;
        }
        if(!showing&&Time.realtimeSinceStartup>deadline){FinishRename(attempt,false,AdError);return true;}
#if UNITY_EDITOR
        if(click&&new Rect(237,713,185,58).Contains(pointer)){FinishRename(attempt,true,"");return true;}
#else
        if(showing)return true;
#endif
        if(escape||(click&&new Rect(28,713,185,58).Contains(pointer)))FinishRename(attempt,false,"");
        return true;
    }
    void DrawRename(){
        Pic(0,225,252,64);
        Label(24,360,402,48,pendingName,23,InkColor);
        Chip(28,713,185,58,TCancel);
#if UNITY_EDITOR
        Label(25,430,400,50,L("광고 테스트 · 실제 광고 아님","Editor ad simulation","広告テスト（エディター）"),18,InkColor);
        Chip(237,713,185,58,L("시청 완료 테스트","Test reward","視聴完了テスト"),true);
#else
        Label(25,430,400,50,L("광고 준비 중…","Loading ad…","広告を準備中…"),18,InkColor);
#endif
    }
}
