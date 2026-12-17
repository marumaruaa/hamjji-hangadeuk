#if UNITY_EDITOR || UNITY_IOS
using UnityEngine;
using System.Runtime.InteropServices;

public partial class HamGame {
#if UNITY_EDITOR
    const string TestSeedKey="ham.editor.testSeeds.v1";
#endif
    const int SeedPack=1000;
    static int SeedCost(Theme map){
        switch(map){
            case Theme.Garden:return 500;
            case Theme.Camp:return 1000;
            case Theme.Ocean:return 1500;
            case Theme.Space:return 2000;
            default:return 0;
        }
    }
    [System.Serializable]
    class SeedWallet {
        public int balance,owned;
        public bool Owns(Theme map)=>SeedCost(map)>0&&(owned&(1<<(int)map))!=0;
#if UNITY_EDITOR
        public bool SpendRename(){
            if(balance<RenamePrice)return false;
            balance-=RenamePrice;return true;
        }
        public bool Credit(){
            if(balance<0||balance>int.MaxValue-SeedPack)return false;
            balance+=SeedPack;
            return true;
        }
        public bool Buy(Theme map,int score){
            int cost=SeedCost(map);
            if(cost==0||Owns(map)||score>=Goal(map)||balance<cost)return false;
            balance-=cost;
            owned|=1<<(int)map;
            return true;
        }
#else
        public bool busy=true;
        public string price="",status="loading";
#endif
    }
    SeedWallet seedWallet=new SeedWallet();
    bool seedDialog,buyingMap;
    bool pressedForCharge;
    float confirmAfter;
    Theme purchaseMap;
    static readonly Rect SeedBalanceRect=new Rect(219,406,184,47);
    static readonly Rect SeedCancel=new Rect(54,470,145,56);
    static readonly Rect SeedConfirm=new Rect(211,470,185,56);
#if UNITY_EDITOR
    void LoadSeeds(){
        seedWallet=JsonUtility.FromJson<SeedWallet>(PlayerPrefs.GetString(TestSeedKey,"{}"))??new SeedWallet();
    }
    bool SpendRenameSeeds(){
        if(!seedWallet.SpendRename())return false;
        PlayerPrefs.SetString(TestSeedKey,JsonUtility.ToJson(seedWallet));
        return true;
    }
#else
    [DllImport("__Internal")] static extern void HamSeedStart();
    [DllImport("__Internal")] static extern void HamSeedBuy();
    [DllImport("__Internal")] static extern int HamSeedRevision();
    [DllImport("__Internal")] static extern System.IntPtr HamSeedRead();
    [DllImport("__Internal")] static extern void HamSeedFree(System.IntPtr data);
    [DllImport("__Internal")] static extern int HamSeedSpend(int map);
    int seedRevision=-1;
    bool walletLoaded;
    void LoadSeeds(){HamSeedStart();}
    void PollSeeds(){
        int version=HamSeedRevision();
        if(version==seedRevision)return;
        var ptr=HamSeedRead();
        if(ptr==System.IntPtr.Zero)return;
        try{
            int before=seedWallet.balance;
            seedWallet=JsonUtility.FromJson<SeedWallet>(Marshal.PtrToStringUTF8(ptr));
            seedRevision=version;
            if(!walletLoaded&&seedWallet.status!="loading"){
                walletLoaded=true;
                int savedMap=PlayerPrefs.GetInt("ham.map",0);
                if(page==Page.Home&&!ranks&&savedMap>0&&savedMap<MapCount&&seedWallet.Owns((Theme)savedMap))
                    selectedMap=(Theme)savedMap;
            }
            if(seedWallet.balance>before&&seedWallet.status=="credited"){
                Sound("Seed");
                confirmAfter=Time.unscaledTime+.6f;
                if(seedDialog&&!buyingMap)seedDialog=false;
            }
        }finally{HamSeedFree(ptr);}
    }
    bool SpendRenameSeeds(){
        if(seedWallet.balance<RenamePrice||HamSeedSpend(0)!=1)return false;
        PollSeeds();return true;
    }
    bool RetryStore=>string.IsNullOrEmpty(seedWallet.price)||seedWallet.status=="failed"||seedWallet.status=="unavailable";
    string StoreMessage=>seedWallet.status switch {
        "loading"=>L("상품을 불러오는 중","Loading product…","商品を読み込み中"),
        "buying"=>L("결제를 확인하고 있어요","Checking purchase…","購入を確認中"),
        "pending"=>L("구매 승인 대기 중","Waiting for approval","承認待ち"),
        "cancelled"=>L("결제를 취소했어요","Purchase canceled","購入をキャンセルしました"),
        "failed"=>L("구매 확인 실패 · 다시 확인해 주세요","Could not verify. Please retry.","購入を確認できません。再試行してください"),
        "unavailable"=>L("지금은 상품을 불러올 수 없어요","Product unavailable","現在購入できません"),
        _=>L("App Store 인앱결제","App Store purchase","App Store 内課金")
    };
#endif
    string SeedText(int count)=>L(count.ToString("N0")+"씨앗",count.ToString("N0")+" seeds",count.ToString("N0")+"粒");
    bool NeedsPack=>!buyingMap||seedWallet.balance<SeedCost(purchaseMap);
    void OpenSeeds(bool forMap){
        purchaseMap=previewMap;buyingMap=forMap;seedDialog=true;pressed=-1;confirmAfter=0;Sound("Tap");
#if !UNITY_EDITOR
        if(NeedsPack&&!seedWallet.busy&&RetryStore)HamSeedStart();
#endif
    }
    void SeedInput(){
        if(Input.GetKeyDown(KeyCode.Escape)){seedDialog=false;pressed=-1;return;}
        int hit=SeedCancel.Contains(pointer)?0:SeedConfirm.Contains(pointer)?1:-1;
        if(Input.GetMouseButtonDown(0)){
            pressedForCharge=NeedsPack;
            pressed=hit==1&&Time.unscaledTime<confirmAfter?-1:hit;
#if !UNITY_EDITOR
            if(hit==1&&seedWallet.busy)pressed=-1;
#endif
        }
        if(!Input.GetMouseButtonUp(0))return;
        int choice=pressed;pressed=-1;
        if(choice<0||hit!=choice)return;
        if(choice==0){seedDialog=false;Sound("Tap");return;}
        bool charge=NeedsPack;
        if(pressedForCharge!=charge||Time.unscaledTime<confirmAfter)return;
#if UNITY_EDITOR
        bool success=charge?seedWallet.Credit():seedWallet.Buy(purchaseMap,best);
        if(!success){
            seedDialog=false;return;
        }
        PlayerPrefs.SetString(TestSeedKey,JsonUtility.ToJson(seedWallet));
        PlayerPrefs.Save();
        Sound(charge?"Seed":"Crown");
        // Even after a top-up the player must separately confirm spending.
        seedDialog=charge&&buyingMap;
        confirmAfter=Time.unscaledTime+.45f;
#else
        if(seedWallet.busy)return;
        if(charge){
            if(RetryStore||seedWallet.status=="pending")HamSeedStart();
            else HamSeedBuy();
            PollSeeds();return;
        }
        if(!MapUnlocked(purchaseMap)&&SeedCost(purchaseMap)>0&&HamSeedSpend((int)purchaseMap)==1){
            PollSeeds();Sound("Crown");seedDialog=false;
        }
#endif
    }
    static readonly Rect ProfileTopUp=new Rect(361,92,45,45);
    void DrawProfileSeeds(float x,float y,bool topUp=false){
        Box(x,y,topUp?136:185,45,SoftColor,17);
        Pic(Bowl.Seed,x+23,y+22,13);
        Label(x+40,y,topUp?89:135,45,SeedText(seedWallet.balance),17,InkColor);
        if(!topUp)return;
        var r=ProfileTopUp;
        Box(r.x,r.y,r.width,r.height,ActionColor,16);
        Box(r.center.x-10,r.center.y-2,20,4,ActionInk,2);
        Box(r.center.x-2,r.center.y-10,4,20,ActionInk,2);
    }
    void DrawSeedBalance(uint accent,uint light){
        Label(44,408,165,42,TMaps,20,accent);
        var r=SeedBalanceRect;
        Box(r.x,r.y,r.width,r.height,light,18);
        Pic(Bowl.Seed,r.x+22,r.y+23,13);
        Label(r.x+40,r.y,108,r.height,seedWallet.balance.ToString("N0"),18,InkColor);
        Label(r.x+143,r.y,34,r.height,"+",23,accent);
    }
    void DrawSeedDialog(){
        bool charge=NeedsPack;
        int cost=SeedCost(purchaseMap),balance=seedWallet.balance;
        Box(-600,-600,1800,2000,0x22132e,0,.58f);
        Box(30,217,390,336,OutlineColor,30);
        Box(35,222,380,326,PanelColor,26);
        Pic(Bowl.Seed,225,221,26,-20);
        Label(48,258,354,42,charge?L("씨앗 충전","Top up seeds","種をチャージ"):MapName(purchaseMap),23,InkColor);
#if UNITY_EDITOR
        string status=L("테스트 전용 · 실제 결제 없음","Test only · No real payment","テスト用・実際の課金なし");
        string pack=L("1,000원 → 1,000씨앗","KRW 1,000 → 1,000 seeds","1,000ウォン → 種1,000粒");
        string buy=L("가상 충전","Test top-up","仮チャージ");
        string note=L("에디터 가상 충전","Simulated top-up","仮想チャージ");
#else
        string status=charge?StoreMessage:L("보유 씨앗으로 해금","Use your seeds","所持している種で解放");
        string pack=SeedText(SeedPack)+(RetryStore?"":" · "+seedWallet.price);
        string buy=seedWallet.busy?L("확인 중","Checking…","確認中"):
            RetryStore||seedWallet.status=="pending"?L("다시 확인","Retry","再確認"):L("구매하기","Buy","購入");
        string note=L("이 기기에만 저장돼요","Saved only on this device","この端末にのみ保存されます");
#endif
        Label(47,304,356,32,status,15,AccentColor);
        Box(54,346,342,105,CardColor,20);
        string prompt=charge?pack:
            L(SeedText(cost)+"으로 해금할까요?","Unlock for "+SeedText(cost)+"?",SeedText(cost)+"で解放しますか？");
        Label(60,352,330,34,prompt,18,InkColor);
        string after=((long)balance+(charge?SeedPack:-cost)).ToString("N0");
        Label(60,385,330,30,L("잔액 ","Balance ","残高 ")+balance.ToString("N0")+" → "+after,16,InkColor);
        string detail=charge?note:L("점수는 그대로 유지돼요","Your score stays the same","スコアは変わりません");
        Label(60,414,330,28,detail,14,AccentColor);
        Chip(SeedCancel.x,SeedCancel.y,SeedCancel.width,SeedCancel.height,L("취소","Cancel","キャンセル"));
        Chip(SeedConfirm.x,SeedConfirm.y,SeedConfirm.width,SeedConfirm.height,
            charge?buy:L("해금하기","Unlock","解放する"),true);
    }
}
#endif
