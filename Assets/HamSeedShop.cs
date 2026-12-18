#if UNITY_EDITOR || UNITY_IOS
using UnityEngine;
using System.Runtime.InteropServices;

public partial class HamGame {
#if UNITY_EDITOR
    const string TestSeedKey="ham.editor.testSeeds.v1";
#endif
    [System.Serializable]
    class SeedOffer {
        public int amount,bonus;
        public string price;
        public int Total=>amount+bonus;
#if UNITY_EDITOR
        public SeedOffer(int amount,int bonus){
            this.amount=amount;this.bonus=bonus;
            price="₩"+amount.ToString("N0");
        }
#endif
    }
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
        public bool Credit(SeedOffer offer){
            if(balance<0||balance>int.MaxValue-offer.Total)return false;
            balance+=offer.Total;
            return true;
        }
        public bool Buy(Theme map,int score){
            int cost=SeedCost(map);
            if(cost==0||Owns(map)||score>=Goal(map)||balance<cost)return false;
            balance-=cost;
            owned|=1<<(int)map;
            return true;
        }
#endif
        // Unity requires the same serialized StoreKit snapshot fields in Editor and iOS.
        public bool busy=true;
        public string status="loading";
        public SeedOffer[] offers;
    }
    SeedWallet seedWallet=new SeedWallet();
    bool seedDialog,buyingMap;
    bool pressedForCharge;
    float confirmAfter;
    Theme purchaseMap;
    static readonly Rect SeedBalanceRect=new Rect(219,96,184,47);
    static readonly Rect SeedCancel=new Rect(54,470,145,56);
    static readonly Rect SeedConfirm=new Rect(211,470,185,56);
#if UNITY_EDITOR
    static SeedOffer[] TestSeedOffers()=>new[]{new SeedOffer(500,0),new SeedOffer(1000,0),new SeedOffer(1500,100),new SeedOffer(3000,500)};
    void LoadSeeds(){
        seedWallet=JsonUtility.FromJson<SeedWallet>(PlayerPrefs.GetString(TestSeedKey,"{}"))??new SeedWallet();
        seedWallet.busy=false;
        seedWallet.offers=TestSeedOffers();
    }
    bool SpendRenameSeeds(){
        if(!seedWallet.SpendRename())return false;
        PlayerPrefs.SetString(TestSeedKey,JsonUtility.ToJson(seedWallet));
        return true;
    }
#else
    [DllImport("__Internal")] static extern void HamSeedStart();
    [DllImport("__Internal")] static extern void HamSeedBuy(int amount);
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
                selectedPack=-1;pressed=-1;
                if(seedDialog&&!buyingMap)seedDialog=false;
            }
            if(selectedPack>=0&&!PackReady(selectedPack))selectedPack=-1;
        }finally{HamSeedFree(ptr);}
    }
    bool SpendRenameSeeds(){
        if(seedWallet.balance<RenamePrice||HamSeedSpend(0)!=1)return false;
        PollSeeds();return true;
    }
    bool RetryStore=>seedWallet.status=="failed"||seedWallet.status=="unavailable";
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
    bool SeedGrid=>NeedsPack&&selectedPack<0;
    const int PackCount=4;
    int selectedPack=-1;
    static Rect SeedCard(int i)=>new Rect(41+190*(i%2),193+192*(i/2),178,180);
    static readonly Rect SeedClose=new Rect(112,656,226,57);
    static readonly Rect SeedRefresh=new Rect(115,598,220,46);
    SeedOffer Offer(int i){
        var items=seedWallet.offers;
        return items!=null&&i>=0&&i<items.Length?items[i]:null;
    }
    bool PackReady(int i)=>!string.IsNullOrEmpty(Offer(i)?.price);
    bool MissingPack{
        get{for(int i=0;i<PackCount;i++)if(!PackReady(i))return true;return false;}
    }
    void OpenSeeds(bool forMap){
        purchaseMap=previewMap;buyingMap=forMap;seedDialog=true;selectedPack=-1;
        pressed=-1;confirmAfter=0;Sound("Tap");
#if !UNITY_EDITOR
        if(NeedsPack&&!seedWallet.busy&&(MissingPack||RetryStore))HamSeedStart();
#endif
    }
    void SeedBack(){
        if(NeedsPack&&selectedPack>=0)selectedPack=-1;
        else seedDialog=false;
        pressed=-1;Sound("Tap");
    }
    void SeedInput(){
        if(Input.GetKeyDown(KeyCode.Escape)){SeedBack();return;}
        int hit=-1;
        if(SeedGrid){
            if(SeedClose.Contains(pointer))hit=0;
            for(int i=0;i<PackCount;i++)if(PackReady(i)&&SeedCard(i).Contains(pointer))hit=i+2;
            if(MissingPack&&SeedRefresh.Contains(pointer))hit=6;
        }else if(SeedCancel.Contains(pointer))hit=0;
        else if(SeedConfirm.Contains(pointer))hit=1;
        if(Input.GetMouseButtonDown(0)){
            pressedForCharge=NeedsPack;
            pressed=hit;
        }
        if(!Input.GetMouseButtonUp(0))return;
        int choice=pressed;pressed=-1;
        if(choice<0||hit!=choice||pressedForCharge!=NeedsPack)return;
        if(choice==0){SeedBack();return;}
        if(seedWallet.busy||Time.unscaledTime<confirmAfter)return;
        if(choice==6){
#if !UNITY_EDITOR
            HamSeedStart();PollSeeds();
#endif
            return;
        }
        if(choice>=2){
            selectedPack=choice-2;Sound("Tap");return;
        }
        bool charge=NeedsPack;
        if(charge&&!PackReady(selectedPack)){selectedPack=-1;return;}
#if UNITY_EDITOR
        bool success=charge?seedWallet.Credit(Offer(selectedPack)):seedWallet.Buy(purchaseMap,best);
        if(!success)return;
        PlayerPrefs.SetString(TestSeedKey,JsonUtility.ToJson(seedWallet));
        PlayerPrefs.Save();
        Sound(charge?"Seed":"Crown");
        selectedPack=-1;
        seedDialog=charge&&buyingMap;
        confirmAfter=Time.unscaledTime+.45f;
#else
        if(charge){
            if(RetryStore||seedWallet.status=="pending"){selectedPack=-1;HamSeedStart();}
            else HamSeedBuy(Offer(selectedPack).amount);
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
        Label(44,98,165,42,TMaps,20,accent);
        var r=SeedBalanceRect;
        Box(r.x,r.y,r.width,r.height,light,18);
        Pic(Bowl.Seed,r.x+22,r.y+23,13);
        Label(r.x+40,r.y,108,r.height,seedWallet.balance.ToString("N0"),18,InkColor);
        Label(r.x+143,r.y,34,r.height,"+",23,accent);
    }
    void DrawSeedGrid(){
        Box(22,63,406,674,OutlineColor,31);
        Box(27,68,396,664,PanelColor,27);
        Label(40,81,370,49,L("씨앗 상점","Seed Shop","種ショップ"),26,InkColor);
        Box(97,133,256,43,SoftColor,18);
        Pic(Bowl.Seed,123,154,14,-18);
        Label(143,133,198,43,SeedText(seedWallet.balance),18,InkColor);
        for(int i=0;i<PackCount;i++){
            var offer=Offer(i);
            var r=SeedCard(i);
            bool ready=PackReady(i)&&!seedWallet.busy;
            float cx=r.center.x,y=r.y+(ready&&pressed==i+2?3:0);
            Box(r.x,y+3,r.width,r.height,SoftColor,21);
            Box(r.x,y,r.width,r.height,CardColor,21);
            if(offer==null){Label(r.x,y+55,r.width,70,"…",26,InkColor);continue;}
            int bonus=offer.bonus;
            float cy=y+(bonus>0?39:51);
            Box(cx-43,cy+16,86,10,OutlineColor,5,.14f);
            if(i>=2)Pic(Bowl.Seed,cx,cy-14,15,8);
            if(i==3){
                Pic(Bowl.Seed,cx-28,cy-7,14,-44);
                Pic(Bowl.Seed,cx+28,cy-7,14,42);
            }
            if(i>0){
                Pic(Bowl.Seed,cx-19,cy+5,16,-23);
                Pic(Bowl.Seed,cx+19,cy+5,16,21);
            }
            Pic(Bowl.Seed,cx,cy+(i>0?8:0),i>0?17:22,-8);
            Label(r.x+4,y+(bonus>0?67:82),170,35,SeedText(offer.Total),20,InkColor);
            if(bonus>0){
                Box(cx-76,y+101,152,25,SoftColor,12);
                Label(cx-74,y+101,148,25,offer.amount.ToString("N0")+" + "+bonus+L(" 보너스"," bonus"," ボーナス"),14,InkColor);
            }
            Box(cx-78,y+132,156,40,ready?ActionColor:SoftColor,16);
            string price=PackReady(i)?offer.price:L("판매 준비 중","Unavailable","準備中");
            Label(cx-76,y+132,152,40,price,18,ready?ActionInk:InkColor);
        }
#if UNITY_EDITOR
        Label(36,585,378,51,L("가상 충전 · 실제 결제 없음","Test only · No payment","テスト用・実際の課金なし"),16,AccentColor);
#else
        Label(32,573,386,27,StoreMessage,14,AccentColor);
        if(MissingPack&&!seedWallet.busy)Chip(115,598,220,46,L("상품 새로고침","Refresh offers","商品を再読み込み"));
#endif
        if(buyingMap&&!MissingPack)
            Label(34,620,382,30,MapName(purchaseMap)+" · "+SeedText(SeedCost(purchaseMap)-seedWallet.balance)+L(" 부족"," needed"," 不足"),15,InkColor);
        Chip(SeedClose.x,SeedClose.y,SeedClose.width,SeedClose.height,L("닫기","Close","閉じる"));
    }
    void DrawSeedDialog(){
        bool charge=NeedsPack;
        int cost=SeedCost(purchaseMap),balance=seedWallet.balance;
        Box(-600,-600,1800,2000,0x22132e,0,.58f);
        if(SeedGrid){DrawSeedGrid();return;}
        var offer=charge?Offer(selectedPack):null;
        if(charge&&offer==null){DrawSeedGrid();return;}
        string pack=charge?SeedText(offer.Total)+" · "+offer.price:"";
        Box(30,217,390,336,OutlineColor,30);
        Box(35,222,380,326,PanelColor,26);
        Pic(Bowl.Seed,225,221,26,-20);
        Label(48,258,354,42,charge?L("씨앗 충전","Top up seeds","種をチャージ"):MapName(purchaseMap),23,InkColor);
#if UNITY_EDITOR
        string status=L("테스트 전용 · 실제 결제 없음","Test only · No real payment","テスト用・実際の課金なし");
        string buy=L("가상 충전","Test top-up","仮チャージ");
        string note=L("에디터 가상 충전","Simulated top-up","仮想チャージ");
#else
        string status=charge?StoreMessage:L("보유 씨앗으로 해금","Use your seeds","所持している種で解放");
        string buy=seedWallet.busy?L("확인 중","Checking…","確認中"):
            RetryStore||seedWallet.status=="pending"?L("다시 확인","Retry","再確認"):L("구매하기","Buy","購入");
        string note=L("이 기기에만 저장돼요","Saved only on this device","この端末にのみ保存されます");
#endif
        Label(47,304,356,32,status,15,AccentColor);
        Box(54,346,342,105,CardColor,20);
        string prompt=charge?pack:
            L(SeedText(cost)+"으로 해금할까요?","Unlock for "+SeedText(cost)+"?",SeedText(cost)+"で解放しますか？");
        Label(60,352,330,34,prompt,18,InkColor);
        string after=((long)balance+(charge?offer.Total:-cost)).ToString("N0");
        Label(60,385,330,30,L("잔액 ","Balance ","残高 ")+balance.ToString("N0")+" → "+after,16,InkColor);
        string detail=charge?note:L("점수는 그대로 유지돼요","Your score stays the same","スコアは変わりません");
        Label(60,414,330,28,detail,14,AccentColor);
        Chip(SeedCancel.x,SeedCancel.y,SeedCancel.width,SeedCancel.height,charge?TBack:L("취소","Cancel","キャンセル"));
        Chip(SeedConfirm.x,SeedConfirm.y,SeedConfirm.width,SeedConfirm.height,
            charge?buy:L("해금하기","Unlock","解放する"),true);
    }
}
#endif
