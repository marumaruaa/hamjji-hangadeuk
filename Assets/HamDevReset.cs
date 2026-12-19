#if UNITY_EDITOR
using UnityEngine;

public partial class HamGame {
    enum ResetItem { Score, Pets, Maps, Cookies, Seeds, Events, All }
    const string LocalPetsKey="ham.editor.localPets.v1";
    bool localPetReset=>PlayerPrefs.GetInt(LocalPetsKey)==1;
    bool resetOpen,resetButtonDown;
    ResetItem? pendingReset;
    int resetPress=-1;
    readonly string[] resetLabels={"최고 기록","햄찌와 이름","맵과 최고 기록","쿠키 100개로","테스트 씨앗 0개로","이벤트와 안내","전체 진행 초기화"};
    readonly string[] resetDetails={
        "최고점이 0이 되고 점수로 연 맵이 잠겨요.",
        "새싹이만 남고 이름과 무료 변경 횟수를 복구해요.",
        "최고점과 테스트 맵 구매 내역을 지워요.",
        "쿠키 잔액만 100개로 바꿔요.",
        "테스트 씨앗만 지우고 구매한 맵은 유지해요.",
        "맵 첫 보상, 안내, 외계인 친구와 이름을 초기화해요.",
        "외계인 친구를 포함한 진행을 지우고 다시 시작해요."
    };
    Rect ResetRect(int id){
        if(pendingReset.HasValue)return new Rect(id==0?58:232,473,160,56);
        if(id==8)return new Rect(49,632,352,52);
        return id<6?new Rect(49+id%2*181,254+id/2*78,171,62):new Rect(49,493+(id-6)*73,352,57);
    }
    bool DevResetInput(){
        bool button=testing&&!ranks&&!paused&&page==Page.Play&&!game.Over&&
            new Rect(8,6-extraY,94,40).Contains(pointer);
        if(!resetOpen&&Input.GetMouseButtonDown(0)&&button){
            resetButtonDown=true;aim=false;return true;
        }
        bool openByTap=resetButtonDown&&button&&Input.GetMouseButtonUp(0);
        if(resetButtonDown&&!Input.GetMouseButton(0))resetButtonDown=false;
        if(resetButtonDown)return true;
        if(openByTap||Input.GetKeyDown(KeyCode.F6)){
            if(!resetOpen&&(ranks||(!testing&&page!=Page.Home)||village?.held!=null))return false;
            resetOpen=!resetOpen;pendingReset=null;
            aim=false;pressed=pressedStage=resetPress=-1;pressedPet=null;
            return true;
        }
        if(!resetOpen)return false;
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(pendingReset.HasValue)pendingReset=null;else resetOpen=false;
            resetPress=-1;return true;
        }
        int hit=-1;
        for(int i=0;i<(pendingReset.HasValue?2:localPetReset?9:8);i++)if(ResetRect(i).Contains(pointer))hit=i;
        if(Input.GetMouseButtonDown(0))resetPress=hit;
        if(!Input.GetMouseButtonUp(0))return true;
        int choice=resetPress;resetPress=-1;
        if(choice<0||choice!=hit)return true;
        if(pendingReset.HasValue){
            if(choice==1){
                ApplyDevReset(pendingReset.Value);
                resetOpen=false;
            }
            pendingReset=null;
        }else if(choice==8){
            PlayerPrefs.DeleteKey(LocalPetsKey);
            PlayerPrefs.Save();
            resetOpen=false;
        }else if(choice==7)resetOpen=false;
        else pendingReset=(ResetItem)choice;
        return true;
    }
    void DrawDevReset(){
        Box(-600,-600,1800,2000,0x362337);
        bool confirm=pendingReset.HasValue;
        Box(26,confirm?230:131,398,confirm?340:localPetReset?573:530,PanelColor,30);
        void Key(int id,string text,bool active=false){
            var r=ResetRect(id);
            Chip(r.x,r.y+(resetPress==id?3:0),r.width,r.height,text,active);
        }
        if(confirm){
            int i=(int)pendingReset.Value;
            Label(43,253,364,48,resetLabels[i],23,InkColor);
            Label(45,313,360,44,resetDetails[i],16,InkColor);
            Label(43,354,364,40,"진행 중인 판은 종료돼요.",15,InkColor);
            Label(43,401,364,37,"되돌릴 수 없어요. 초기화할까요?",17,AccentColor);
            Key(0,"취소");Key(1,"초기화",true);
            return;
        }
        CookieIcon(225,136,34);
        Label(44,175,362,43,"개발자 초기화",24,InkColor);
        Label(44,213,362,32,localPetReset?"햄찌 해금 · 기기 기록 사용 중":"에디터 전용 · 온라인 기록 유지",15,AccentColor);
        for(int i=0;i<7;i++)Key(i,resetLabels[i],i==6);
        Key(7,"닫기");
        if(localPetReset)Key(8,"다음 재생부터 클라우드 해금 동기화");
    }
    void ApplyDevReset(ResetItem item){
        bool Has(ResetItem option)=>item==ResetItem.All||item==option;
        if(testing)ToggleTest();
        Home();
        if(Has(ResetItem.Score)||Has(ResetItem.Maps)){
            best=0;PlayerPrefs.SetInt("best.v2",0);
        }
        if(Has(ResetItem.Pets)){
            PlayerPrefs.SetInt(LocalPetsKey,1);previewAllHamsters=false;
            profile.mask=1;profile.icon=selected=0;
            namedMask=0;PlayerPrefs.DeleteKey("ham.named");
            for(int i=0;i<IntroCount;i++){
                petNames[i]=null;PlayerPrefs.DeleteKey(PetKey+i);
            }
            PlayerPrefs.SetInt("ham.mask",1);PlayerPrefs.SetInt("ham.icon",0);
        }
        if(Has(ResetItem.Cookies)){
            giftPending=item==ResetItem.All;
            cookies=giftPending?0:WelcomeCookies;
            if(giftPending)PlayerPrefs.DeleteKey(WalletKey);
            else PlayerPrefs.SetInt(WalletKey,cookies);
        }
        if(Has(ResetItem.Seeds))seedWallet.balance=0;
        if(Has(ResetItem.Maps))seedWallet.owned=0;
        if(Has(ResetItem.Maps)||Has(ResetItem.Seeds))
            PlayerPrefs.SetString(TestSeedKey,JsonUtility.ToJson(seedWallet));
        if(Has(ResetItem.Events)){
            PlayerPrefs.DeleteKey(AlienKey);PlayerPrefs.DeleteKey(ParcelDayKey);skyPreview=0;LoadAlien();
            for(int i=1;i<MapCount;i++)PlayerPrefs.DeleteKey("ham.cookieEvent."+i);
            foreach(var key in new[]{"space.hideGuide","ocean.hideGuide","camp.hideGuide","garden.hidePicnicGuide"})
                PlayerPrefs.DeleteKey(key);
        }
        if(Has(ResetItem.Maps)||!MapUnlocked(selectedMap)){
            selectedMap=Theme.Home;PlayerPrefs.SetInt("ham.map",0);
        }
        if(item==ResetItem.All){
            PlayerPrefs.DeleteKey(QuestKey);
            PlayerPrefs.DeleteKey(RoyalDayKey);
            PlayerPrefs.DeleteKey(AttendanceKey);
            PlayerPrefs.DeleteKey(AttendanceShownKey);
            InitQuests();BeginWelcomeName();
        }
        PlayerPrefs.Save();
        editorMap=practiceMap=null;previewMap=selectedMap;
        cookieNotice=0;village=null;LoadRoomArt();EnsureVillage();
    }
}
#endif
