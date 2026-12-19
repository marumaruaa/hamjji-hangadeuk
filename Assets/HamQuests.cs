using UnityEngine;
using Kind=DailyTasks.Kind;

public partial class HamGame {
    const string AttendanceKey="ham.attendance.v1";
    const string AttendanceShownKey="ham.attendance.shown.v1";
    bool attendanceOnEntry;
    bool ShowEntryAttendance(){
        if(!attendanceOnEntry||Practice)return false;
        attendanceOnEntry=false;
        UpdateQuestDay(true);
        if(!CanAttend||PlayerPrefs.GetInt(AttendanceShownKey,0)>=quests.day)return false;
        questOpen=attendanceTab=true;
        pressed=questPressed=-1;
        ClearAttendancePreview();
        // Dismissing the panel leaves the reward available for manual collection.
        PlayerPrefs.SetInt(AttendanceShownKey,quests.day);
        PlayerPrefs.Save();
        return true;
    }
    // Day stamp and position share one key. Missing a date never resets a streak.
    int attendance;
    bool attendanceTab;
    int attendancePressed=-1;
    static int AttendanceReward(int day)=>day==7?100:30;
    static int NextAttendance(int saved,int today)=>today>saved/10?saved%10%7+1:0;
    bool CanAttend=>!questClockBehind&&NextAttendance(attendance,quests.day)>0;
    bool AttendancePreview=>previewDay>0;
    int previewDay,previewEarned;
    bool previewTaken;
    Rect DailyTab(int i)=>new Rect(29+119*i,56,113,48);
    Rect AttendanceButton=>new Rect(65,566,320,61);
    void ClearAttendancePreview(){
        previewDay=previewEarned=0;previewTaken=false;attendancePressed=-1;
    }
    void ClaimAttendance(){
        UpdateQuestDay(true);
        if(Practice||questClockBehind)return;
        int day=NextAttendance(attendance,quests.day);
        if(day==0)return;
        attendance=quests.day*10+day;
        PlayerPrefs.SetInt(AttendanceKey,attendance);
        GiveCookies(AttendanceReward(day));
        Sound("Seed",.36f);
    }
    void AttendanceInput(){
#if UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.F8)){
            previewDay=previewDay==0?7:previewDay==7?1:0;
            previewTaken=false;previewEarned=0;attendancePressed=-1;return;
        }
#endif
        bool inside=AttendanceButton.Contains(pointer);
        if(Input.GetMouseButtonDown(0))attendancePressed=inside?1:-1;
        if(!Input.GetMouseButtonUp(0))return;
        bool claim=inside&&attendancePressed==1;
        attendancePressed=-1;
        if(!claim)return;
        if(AttendancePreview){
            if(!previewTaken){previewTaken=true;previewEarned=AttendanceReward(previewDay);Sound("Seed",.36f);}
        }else ClaimAttendance();
    }
    void DrawAttendance(){
        bool ready=AttendancePreview?!previewTaken:CanAttend;
        int day=AttendancePreview?previewDay:ready?NextAttendance(attendance,quests.day):attendance%10;
        int taken=ready?day-1:day;
        Label(37,151,376,45,L("햄찌의 7일 출석 선물","7 Days of Gifts","7日間の出席プレゼント"),23,InkColor);
        Label(36,195,378,31,L("하루 쉬어도 이어서 받을 수 있어요!","Miss a day? Pick up where you left off!","お休みしても続きからもらえるよ！"),15,AccentColor);
        for(int i=1;i<=7;i++){
            bool last=i==7,done=i<=taken,today=i==day;
            float x=i<=4?34+(i-1)*97:34+(i-5)*97,y=i<=4?241:385,w=last?188:90;
            Box(x,y,w,132,today?ActionColor:SoftColor,20);
            Box(x+3,y+3,w-6,126,today?PanelColor:CardColor,17);
            Label(x+4,y+6,w-8,27,L(i+"일차","Day "+i,i+"日目"),15,InkColor);
            if(last){
                BalloonGift(x+48,y+64,.73f);
                Pic(0,x+125,y+63,29,0,Bowl.Ball.Face.Happy);
                Glint(x+155,y+39,8);
            }else if(done)Pic(i-1,x+45,y+64,26,0,Bowl.Ball.Face.Happy);
            else CookieIcon(x+45,y+64,23);
            if(done){
                Box(x+8,y+97,w-16,26,SoftColor,13);
                Label(x+9,y+97,w-18,26,L("받았어요","Claimed","受取済み"),13,InkColor);
            }else{
                if(last)CookieIcon(x+55,y+108,13);
                Label(x+3,y+93,w-6,31,"+"+AttendanceReward(i),18,AccentColor);
            }
        }
        string note=ready?L("아래 버튼을 눌러 선물을 받아요!","Tap below to claim your gift!","下のボタンでプレゼントをもらおう！"):
            day==7?L("7일 완주! 다음 출석은 1일차부터예요.","All seven! Next check-in starts a new week.","7日間達成！次は1日目からだよ。"):
                L("내일 또 만나요, 집사님!","See you tomorrow!","また明日ね！");
        Label(34,522,382,34,note,16,InkColor);
        var b=AttendanceButton;
        string text=ready?L("출석하고 받기","Check in","出席する"):L("오늘 출석 완료","Checked in","出席済み");
        if(questClockBehind&&!AttendancePreview)text=L("날짜 확인 필요","Check date","日付を確認");
        if(day>0)text+="   +"+AttendanceReward(day);
        Chip(b.x,b.y+(ready&&attendancePressed==1?3:0),b.width,b.height,text,ready);
        string hint=L("한국 시간 자정에 새 선물이 열려요","New gift at midnight KST","韓国時間の午前0時に更新");
#if UNITY_EDITOR
        hint=AttendancePreview?L("F8 · 미리보기 잔액은 저장되지 않아요","F8 · Preview rewards are not saved","F8 · プレビューは保存されません"):
            L("F8 · 7일차 미리보기","F8 · Preview day 7","F8 · 7日目プレビュー");
#endif
        Label(30,638,390,35,hint,14,AccentColor);
    }
    const string QuestKey="ham.quests.v1";
    DailyTasks quests;
    bool questOpen,questClockBehind;
    int questPressed=-1,questSeconds;
    float questRefresh,questNotice;
    int questEarned;
#if UNITY_EDITOR
    DailyTasks questDemo;
#endif
    DailyTasks Board {
        get {
#if UNITY_EDITOR
            if(questDemo!=null)return questDemo;
#endif
            return quests;
        }
    }
    int QuestDisplayBalance{
        get{
#if UNITY_EDITOR
            if(questDemo!=null){
                long balance=cookies;
                for(int i=0;i<4;i++)if(questDemo.Claimed(i))balance+=DailyTasks.Reward(i);
                return (int)System.Math.Min(int.MaxValue,balance);
            }
#endif
            return cookies;
        }
    }
    void InitQuests(){
        attendanceOnEntry=true;
        attendance=PlayerPrefs.GetInt(AttendanceKey,0);
        attendanceTab=false;ClearAttendancePreview();
        quests=PlayerPrefs.HasKey(QuestKey)?JsonUtility.FromJson<DailyTasks>(PlayerPrefs.GetString(QuestKey)):null;
        UpdateQuestDay(true);
    }
    void UpdateQuestDay(bool force=false){
        if(!force&&Time.unscaledTime<questRefresh)return;
        questRefresh=Time.unscaledTime+.5f;
        var now=System.DateTime.UtcNow;
        int day=ParcelDay(now);
        questSeconds=86400-(int)now.AddHours(9).TimeOfDay.TotalSeconds;
        questClockBehind=quests!=null&&day<quests.day;
        if(quests!=null&&day<=quests.day)return;
        quests=DailyTasks.Draw(day);ClearAttendancePreview();
        questPressed=-1;questNotice=0;
#if UNITY_EDITOR
        questDemo=null;
#endif
        SaveQuests();
        PlayerPrefs.Save();
    }
    void SaveQuests()=>PlayerPrefs.SetString(QuestKey,JsonUtility.ToJson(quests));
    void TrackQuest(Kind kind,int value=1){
        if(Practice||questClockBehind)return;
#if UNITY_EDITOR
        if(editorMap.HasValue||previewAllHamsters)return;
#endif
        if(quests.Record(kind,value))SaveQuests();
    }
    void TrackQuestScore(){
        if(!game.ateSeed)TrackQuest(Kind.Merge);
        if(game.lastAward==4)TrackQuest(Kind.MakeFive);
        if(game.lastAward==6)TrackQuest(Kind.MakeSeven);
        TrackQuest(Kind.Score,game.score);
    }
    bool QuestPetTap(float x,float y){
        if(!room.Tap(x,y))return false;
        TrackQuest(Kind.Pet);
        if(room==village&&!ranks&&room.focus!=null)DreamTap(room.focus.id);
        if(room==village&&!ranks&&room.focus!=null)RoyalTap(room.focus.id);
        if(room==village&&!ranks&&room.focus?.id==7&&HasIntro(7)&&UnityEngine.Random.value<.5f)
            OpenStudio(true);
        return true;
    }
    Rect QuestButton(int i)=>i==4?new Rect(104,684,242,55):new Rect(309,i==3?562:183+121*i,91,58);
    void QuestInput(){
        if(Input.GetKeyDown(KeyCode.Escape)){CloseQuests();return;}
        int tab=DailyTab(0).Contains(pointer)?5:DailyTab(1).Contains(pointer)?6:-1;
        if(Input.GetMouseButtonDown(0)){
            questPressed=tab;attendancePressed=-1;
            if(QuestButton(4).Contains(pointer))questPressed=4;
        }
        if(questPressed>=4){
            if(!Input.GetMouseButtonUp(0))return;
            int action=questPressed;questPressed=-1;
            if(action==4){if(QuestButton(4).Contains(pointer))CloseQuests();return;}
            if(action!=tab||attendanceTab==(tab==6))return;
            attendanceTab=tab==6;ClearAttendancePreview();questNotice=0;
#if UNITY_EDITOR
            questDemo=null;
#endif
            Sound("Tap",.34f);return;
        }
        if(attendanceTab){AttendanceInput();return;}
#if UNITY_EDITOR
        // Preview only. Never mutate the saved board or wallet.
        if(Input.GetKeyDown(KeyCode.F7)){
            if(questDemo!=null)questDemo=null;
            else{
                questDemo=DailyTasks.Draw(quests.day);
                for(int i=0;i<3;i++)questDemo.progress[i]=questDemo.Goal(i);
            }
            questNotice=0;questPressed=-1;return;
        }
#endif
        int hit=-1;
        for(int i=0;i<4;i++)if(QuestButton(i).Contains(pointer))hit=i;
        if(Input.GetMouseButtonDown(0))questPressed=hit;
        if(!Input.GetMouseButtonUp(0))return;
        UpdateQuestDay(true);
        int choice=questPressed;questPressed=-1;
        if(choice<0||hit!=choice)return;
        if(questClockBehind||Practice)return;
        int amount=Board.Claim(choice);
        if(amount==0)return;
        if(Board==quests){
            SaveQuests();
            GiveCookies(amount);
        }
        Sound("Seed",.36f);questEarned=amount;questNotice=Time.unscaledTime+1.6f;
    }
    void CloseQuests(){
        attendanceTab=false;ClearAttendancePreview();
        questOpen=false;questPressed=pressed=-1;questNotice=0;
#if UNITY_EDITOR
        questDemo=null;
#endif
    }
    void DrawQuestIcon(Rect r){
        float x=r.center.x,y=r.center.y;
        Box(x-15,y-16,30,34,0x854b35,7);
        Box(x-13,y-14,26,30,0xffcf81,6);
        Box(x-10,y-11,20,24,0xfffcf0,4);
        Box(x-7,y-18,14,9,0xa35a34,4);
        Box(x-5,y-16,10,5,0xffad73,2);
        for(int i=0;i<3;i++){
            Box(x-8,y-7+7*i,5,5,i==2?0xffad73u:0x41b8a1u,2);
            Box(x-1,y-6+7*i,9,3,0x9c6045,1.5f);
        }
        if(quests!=null&&(quests.HasReward||CanAttend)&&!questClockBehind){
            Box(x+9,y-24,16,16,white,8);Box(x+11,y-22,12,12,0xff504b,6);
        }
    }
    string QuestText(int i){
        int n=Board.Goal(i);
        return Board.kind[i] switch {
            Kind.Round=>L("한 판 끝까지 같이 놀자!","Finish a game with me!","最後まで1回遊ぼう！"),
            Kind.Pet=>L("햄찌를 3번 쓰다듬어 줘!","Tap a hamster 3 times!","ハムを3回なでてね！"),
            Kind.Merge=>L("햄찌를 "+n+"번 합쳐 줘!","Merge "+n+" pairs!","ハムを"+n+"回合体させてね！"),
            Kind.Score=>L("한 판에 "+n+"점을 달성해 줘!","Score "+n+" points in a game!","1回で"+n+"点を目指そう！"),
            Kind.MakeFive=>L("5단계 햄찌를 3번 만들어 줘!","Make 3 level 5 hammies!","レベル5のハムを3匹作ってね！"),
            _=>L("7단계 햄찌를 만나고 싶어!","Make a level 7 hammy!","レベル7のハムに会いたいな！")
        };
    }
    void DrawQuestReward(int i){
        var b=QuestButton(i);
        bool ready=Board.Ready(i)&&!questClockBehind;
        if(questPressed==i&&ready)b.y+=3;
        Box(b.x,b.y,b.width,b.height,ready?ActionColor:SoftColor,17);
        uint ink=ready?ActionInk:InkColor;
        if(Board.Claimed(i)){
            Label(b.x,b.y,b.width,b.height,Board!=quests?L("테스트 완료","Previewed","テスト済み"):L("받았어요","Claimed","受取済み"),15,ink);return;
        }
        float y=b.y+(ready?18:29);
        CookieIcon(b.x+23,y,13);
        Label(b.x+37,y-14,47,28,"+"+DailyTasks.Reward(i),15,ink);
        if(ready)Label(b.x,b.y+30,b.width,24,L("받기","Claim","受け取る"),14,ink);
    }
    void DrawQuestPanel(){
        DrawLobby();
        Box(-600,-600,1800,2000,0x211434,0,.56f);
        Box(15,35,420,730,OutlineColor,32);
        Box(19,39,412,722,PanelColor,29);
        for(int i=0;i<2;i++){
            var tab=DailyTab(i);
            bool active=attendanceTab==(i==1);
            Chip(tab.x,tab.y,tab.width,tab.height,i==0?L("오늘의 부탁","Quests","今日のお願い"):L("출석 보상","Check-in","出席ボーナス"),active);
            if(!active&&!questClockBehind&&(i==0?quests.HasReward:CanAttend))
                Box(tab.xMax-11,tab.y-3,14,14,0xff504b,7);
        }
        DrawCookies(new Rect(272,58,138,44),AttendancePreview?cookies+previewEarned:QuestDisplayBalance);
        string timer=(questSeconds/3600).ToString("00")+":"+((questSeconds/60)%60).ToString("00")+":"+(questSeconds%60).ToString("00");
        Label(31,109,388,30,questClockBehind?L("기기 날짜를 확인해 주세요","Check your device date","端末の日付を確認してね"):
            (Board!=quests||AttendancePreview?L("테스트 미리보기","Preview mode","プレビュー中"):
            L("다음 갱신까지 ","Resets in ","更新まで ")+timer),15,AccentColor);
        Chip(104,684,242,55,TBack,true);
        if(attendanceTab){DrawAttendance();return;}
        for(int i=0;i<3;i++){
            float y=157+121*i;
            Box(32,y,386,110,CardColor,21);
            int id=(profile.mask&(1<<i))!=0?i:0;
            Pic(id,70,y+52,29,0,Board.Done(i)?Bowl.Ball.Face.Happy:Bowl.Ball.Face.Open);
            string level=i==0?L("쉬움","Easy","かんたん"):i==1?L("보통","Normal","ふつう"):L("어려움","Hard","むずかしい");
            Label(102,y+9,198,26,HamInfo(id).name+" · "+level,14,AccentColor);
            Label(99,y+36,203,31,QuestText(i),15,InkColor);
            Box(107,y+81,111,9,SoftColor,5);
            float fraction=(float)Board.progress[i]/Board.Goal(i);
            if(fraction>0)Box(107,y+81,111*fraction,9,ActionColor,5);
            Label(220,y+69,83,31,Board.progress[i]+" / "+Board.Goal(i),13,InkColor);
            DrawQuestReward(i);
        }
        Box(32,528,386,122,CardColor,22);
        BalloonGift(71,588,.86f);
        Label(112,545,188,39,L("모두 완료 선물","All done bonus","コンプリート報酬"),17,InkColor);
        for(int i=0;i<3;i++){
            Box(160+i*37,599,18,18,SoftColor,9);
            if(i<Board.Completed)Glint(169+i*37,608,12);
        }
        DrawQuestReward(3);
        string note=Time.unscaledTime<questNotice?CookieTitle+" +"+questEarned:"";
#if UNITY_EDITOR
        if(questDemo!=null)note=L("테스트 잔액 · 닫으면 실제 잔액으로 돌아가요","Preview only · Balance resets on close","テスト残高・閉じると元に戻ります");
        else if(note=="")note=L("F7 · 완료 미리보기","F7 · Preview completion","F7 · 達成プレビュー");
#endif
        Label(32,651,386,31,note,14,AccentColor);
    }
}
