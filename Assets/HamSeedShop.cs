#if UNITY_EDITOR
using UnityEngine;

// Local play-mode prototype only. Never credit a live purchase from client input.
public partial class HamGame {
    const string TestSeedKey="ham.editor.testSeeds.v1";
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
    class TestWallet {
        public int balance,owned;
        public bool Owns(Theme map)=>SeedCost(map)>0&&(owned&(1<<(int)map))!=0;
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
    }
    TestWallet seedWallet=new TestWallet();
    bool seedDialog,buyingMap;
    float confirmAfter;
    Theme purchaseMap;
    static readonly Rect SeedBalanceRect=new Rect(219,406,184,47);
    static readonly Rect SeedCancel=new Rect(54,470,145,56);
    static readonly Rect SeedConfirm=new Rect(211,470,185,56);
    void LoadTestSeeds(){
        seedWallet=JsonUtility.FromJson<TestWallet>(PlayerPrefs.GetString(TestSeedKey,"{}"))??new TestWallet();
    }
    string SeedText(int count)=>L(count.ToString("N0")+"씨앗",count.ToString("N0")+" seeds",count.ToString("N0")+"粒");
    bool NeedsPack=>!buyingMap||seedWallet.balance<SeedCost(purchaseMap);
    void OpenSeeds(bool forMap){
        purchaseMap=previewMap;buyingMap=forMap;seedDialog=true;pressed=-1;confirmAfter=0;Sound("Tap");
    }
    void SeedInput(){
        if(Input.GetKeyDown(KeyCode.Escape)){seedDialog=false;pressed=-1;return;}
        int hit=SeedCancel.Contains(pointer)?0:SeedConfirm.Contains(pointer)?1:-1;
        if(Input.GetMouseButtonDown(0))pressed=hit==1&&Time.unscaledTime<confirmAfter?-1:hit;
        if(!Input.GetMouseButtonUp(0))return;
        int choice=pressed;pressed=-1;
        if(choice<0||hit!=choice)return;
        if(choice==0){seedDialog=false;Sound("Tap");return;}
        bool charge=NeedsPack;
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
    }
    void DrawProfileSeeds(float x,float y){
        Box(x,y,185,45,SoftColor,17);
        Pic(Bowl.Seed,x+23,y+22,13);
        Label(x+43,y,132,45,SeedText(seedWallet.balance),17,InkColor);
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
        Label(47,304,356,32,L("테스트 전용 · 실제 결제 없음","Test only · No real payment","テスト用・実際の課金なし"),15,AccentColor);
        Box(54,346,342,105,CardColor,20);
        string prompt=charge?L("1,000원 → 1,000씨앗","KRW 1,000 → 1,000 seeds","1,000ウォン → 種1,000粒"):
            L(SeedText(cost)+"으로 해금할까요?","Unlock for "+SeedText(cost)+"?",SeedText(cost)+"で解放しますか？");
        Label(60,352,330,34,prompt,18,InkColor);
        string after=((long)balance+(charge?SeedPack:-cost)).ToString("N0");
        Label(60,385,330,30,L("잔액 ","Balance ","残高 ")+balance.ToString("N0")+" → "+after,16,InkColor);
        string detail=charge&&buyingMap?MapName(purchaseMap)+" · "+SeedText(cost):
            charge?L("에디터 가상 충전","Simulated top-up","仮想チャージ"):L("점수는 그대로 유지돼요","Your score stays the same","スコアは変わりません");
        Label(60,414,330,28,detail,14,AccentColor);
        Chip(SeedCancel.x,SeedCancel.y,SeedCancel.width,SeedCancel.height,L("취소","Cancel","キャンセル"));
        Chip(SeedConfirm.x,SeedConfirm.y,SeedConfirm.width,SeedConfirm.height,
            charge?L("가상 충전","Test top-up","仮チャージ"):L("해금하기","Unlock","解放する"),true);
    }
}
#endif
