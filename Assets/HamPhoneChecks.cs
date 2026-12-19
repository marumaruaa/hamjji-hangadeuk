#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public partial class HamGame {
    [MenuItem("Ham/Check Phone Layouts")]
    public static void CheckPhoneLayouts(){
        // No play mode, network calls or changes to player data.
        var host=new GameObject("Phone layout check"){hideFlags=HideFlags.HideAndDontSave};
        host.SetActive(false);
        try{
            var h=host.AddComponent<HamGame>();
            h.CheckSeedOffers();
            var testShot=new Texture2D(30,40,TextureFormat.RGB24,false);
            try{
                if(!testShot.LoadImage(testShot.EncodeToJPG(95))||testShot.width!=30||testShot.height!=40)
                    throw new System.Exception("Studio JPEG roundtrip failed");
            }finally{DestroyImmediate(testShot);}
            if(h.FitViewport(Rect.zero,800))throw new System.Exception("Empty viewport accepted");
            // Portrait test dimensions in points. Insets are simulated, not device detection.
            var sizes=new (int width,int height)[]{
                (320,568),(320,693),(375,667),(414,736),(375,812),(360,780),
                (390,844),(393,852),(402,874),(414,896),(420,912),(428,926),
                (430,932),(440,956),(450,800),(480,1100)
            };
            int cases=0,controls=0;
            foreach(var (w,height) in sizes)
            foreach(var (upper,lower,side) in new[]{(0,0,0),(20,0,0),(44,34,0),(47,34,0),
                    (50,34,0),(59,34,0),(62,34,0),(80,40,8)})
            foreach(int density in new[]{1,2,3}){
                var area=new Rect(side*density,lower*density,(w-side)*density,(height-upper-lower)*density);
                controls+=h.CheckPhoneArea(area,height*density);
                cases++;
            }
            Debug.Log($"Phone layout PASS: {cases} viewport cases, {controls} rectangle and touch checks");
        }finally{DestroyImmediate(host);}
    }
    void CheckSeedOffers(){
        var wallet=JsonUtility.FromJson<SeedWallet>("{\"balance\":250,\"owned\":2}");
        wallet.offers=TestSeedOffers();
        int[] totals={500,1000,1600,3500};
        for(int i=0;i<PackCount;i++){
            int before=wallet.balance;
            if(!wallet.Credit(wallet.offers[i])||wallet.balance!=before+totals[i])
                throw new System.Exception("Incorrect seed credit "+i);
            wallet=JsonUtility.FromJson<SeedWallet>(JsonUtility.ToJson(wallet));
        }
        if(wallet.balance!=6850||wallet.owned!=2||!wallet.SpendRename()||wallet.balance!=6350)
            throw new System.Exception("Seed balance or previous map ownership lost");
        wallet.balance=int.MaxValue-3499;
        if(wallet.Credit(wallet.offers[3]))throw new System.Exception("Seed overflow");
        seedWallet=JsonUtility.FromJson<SeedWallet>("{\"balance\":40,\"offers\":[{\"amount\":500,\"bonus\":0,\"price\":\"\"},{\"amount\":1000,\"bonus\":0,\"price\":\"$0.99\"}]}");
        if(PackReady(0)||!PackReady(1)||PackReady(2)||!MissingPack)
            throw new System.Exception("Unavailable products must not be purchasable");
        Debug.Log("Seed shop PASS: four credits, JSON persistence, map ownership, rename, overflow, partial catalog");
    }
    int CheckPhoneArea(Rect area,int height){
        if(!FitViewport(area,height))throw new System.Exception("Invalid viewport "+area);
        int checks=0;
        void Check(string name,Rect r){
            var a=new Vector2(left+r.xMin*scale,height-top-r.yMax*scale);
            var b=new Vector2(left+r.xMax*scale,height-top-r.yMin*scale);
            const float tolerance=.01f;
            if(r.width<=0||r.height<=0||a.x<area.xMin-tolerance||a.y<area.yMin-tolerance||
                b.x>area.xMax+tolerance||b.y>area.yMax+tolerance)
                throw new System.Exception($"{name} outside {area}: {r}");
            foreach(float f in new[]{.03f,.5f,.97f}){
                var p=BoardPoint(Vector2.Lerp(a,b,f),height);
                if(!r.Contains(p)||Vector2.Distance(p,new Vector2(r.x+r.width*f,r.yMax-r.height*f))>tolerance)
                    throw new System.Exception($"{name} touch mismatch: {area}");
            }
            checks++;
        }
        void Group(string name,int count,System.Func<int,Rect> rect){
            for(int i=0;i<count;i++){
                var r=rect(i);
                Check(name+i,r);
                for(int j=0;j<i;j++)if(r.Overlaps(rect(j)))
                    throw new System.Exception($"{name} {i} overlaps {j} at {area}");
            }
        }
        Check("board",new Rect(0,0,450,800));
        Group("lobby",12,LobbyRect);
        Check("pause",PauseButton);
        Check("stages",StageBar);
        Check("room",new Rect(0,RoomTop,450,600));
        Group("games",games.Length,GameCard);
        Check("game back",PickerBack);
        Group("maps",PreviewCount,MapButton);
        Check("map back",MapButton(MapBack));
        Check("map apply",MapButton(MapApply));
        Group("profile",12,Slot);
        Check("join",JoinGame);
        Check("nickname",RollName);
        Check("details",IntroPick);
        Group("studio links",2,i=>StudioKey(i==1));
        Group("studio choices",3,PhotoKey);
        Group("photo controls",2,i=>PhotoBottom(i==1));
        Check("photo close",PhotoClose);
        Check("close",IntroClose);
        Group("quests",5,QuestButton);
        Group("tabs",2,DailyTab);
        Check("attendance",AttendanceButton);
        Check("shop",SeedBalanceRect);
        Group("seed packs",PackCount,SeedCard);
        Check("close shop",SeedClose);
        Check("refresh",SeedRefresh);
        Check("buy",SeedConfirm);
        Check("cancel",SeedCancel);
        return checks;
    }
}
#endif
