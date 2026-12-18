using UnityEngine;

public partial class HamGame {
    enum Lang { Korean, English, Japanese }
    Lang language;
    Font nameFont;
    bool JP=>language==Lang.Japanese;
    bool EN=>language==Lang.English;
    string L(string ko,string en,string ja)=>JP?ja:EN?en:ko;
    void InitLanguage(){
        nameFont=Resources.Load<Font>("Fonts/Jua-Regular");
        var system=Application.systemLanguage;
        int initial=system==SystemLanguage.Korean?0:system==SystemLanguage.Japanese?2:1;
        language=(Lang)Mathf.Clamp(PlayerPrefs.GetInt("ham.lang",initial),0,2);
        ApplyLanguage();
    }
    void ApplyLanguage(){
        font=Resources.Load<Font>(JP?"Fonts/ZenMaruGothic-Bold":"Fonts/Jua-Regular");
        styles.Clear();
    }
    void CycleLanguage(){
        language=(Lang)(((int)language+(pointer.x<225?2:1))%3);
        ApplyLanguage();
        PlayerPrefs.SetInt("ham.lang",(int)language);PlayerPrefs.Save();
    }
    string RankText(int n)=>L(n+"위","#"+n,n+"位");
    string ScoreText(string n)=>L(n+"점",n+" pts",n+"点");
    string LevelText(int n)=>L(n+"단계","Lv. "+n,"Lv. "+n);
    void Logo(bool home){
        Rect r=home?new Rect(16,82-extraY,418,84):new Rect(100,1-extraY,250,50);
        if(language==Lang.Korean&&title){GUI.DrawTexture(r,title);return;}
        int size=JP?(home?32:19):(home?48:29);
        float border=home?4:2;
        Label(r.x,r.y+border*1.6f,r.width,r.height,TTitle,size,0xbf7752);
        for(int i=0;i<12;i++){
            float a=i*Mathf.PI/6;
            Label(r.x+Mathf.Cos(a)*border,r.y+Mathf.Sin(a)*border,r.width,r.height,TTitle,size,white);
        }
        Label(r.x,r.y,r.width,r.height,TTitle,size,berry);
    }
    string TPlay=>L("시작하기","Play","スタート");
    string TSettings=>L("설정","Settings","設定");
    string TRanks=>L("랭킹","Rankings","ランキング");
    string THamProfile=>L("햄찌 프로필","Hammy Profile","ハムのプロフィール");
    string TExit=>L("종료하기","Quit","終了");
    string TSwipe=>L("홈 화면으로 쓸어올려 종료해요","Swipe up to go home","上にスワイプしてホームへ");
    string TOK=>L("확인","OK","OK");
    string TAskExit=>L("게임을 종료할까요?","Quit the game?","ゲームを終了しますか？");
    string TCancel=>L("취소","Cancel","キャンセル");
    string TGuide=>L("낙하 안내선","Drop guide","落下ガイド");
    string TPoints=>L("획득 점수 표시","Show points","獲得スコア表示");
    string TOn=>L("켜짐","On","オン");
    string TOff=>L("꺼짐","Off","オフ");
    string TMusic=>L("배경음악","Music","BGM");
    string TEffects=>L("효과음","Sounds","効果音");
    string TBack=>L("돌아가기","Back","戻る");
    string TFull=>L("사육장이 꽉 찼어!","All full!","ケージがいっぱい！");
    string TPause=>L("잠깐 쉬는 중","Paused","ひとやすみ");
    string TAgain=>L("한 번 더","Play again","もう一度");
    string TContinue=>L("계속하기","Resume","つづける");
    string THome=>L("시작 메뉴로","Main menu","タイトルへ");
    string TRestart=>L("처음부터","Restart","やり直す");
    string TBest=>L("최고 기록","Best","ベスト");
    string TPractice=>L("연습 모드","Practice","練習モード");
    string TScore=>L("점수","Score","スコア");
    string TNext=>L("다음","Next","次");
    string TDrop=>L("좌우로 움직이고 놓아 봐!","Drag to aim, release to drop!","左右に動かして、指を離そう！");
    string TMatch=>L("같은 햄찌끼리 만나면 한 단계 성장해요","Match two hamsters to make a bigger one!","同じハムちゃんをくっつけると大きくなるよ");
    string TTest=>L("F2 테스트","F2 Test","F2 テスト");
    string TSeed=>L("씨앗을 먹으면 한 단계 커져요!","A seed makes your hamster grow!","タネを食べるとひとつ大きくなるよ！");
    string TLocal=>L("기기 기록만 저장","Saved on this device","端末にのみ保存");
    string TChecking=>L("순위 확인 중","Checking rank…","順位を確認中…");
    string TRankError=>L("온라인 순위 확인 실패","Rank unavailable","順位を取得できません");
    string TLoading=>L("랭킹을 불러오는 중","Loading rankings…","ランキングを読み込み中…");
    string TOffline=>L("클라우드 연결 전이에요","Cloud not connected","クラウド未接続");
    string TFirst=>L("첫 기록을 남겨 보세요","Be the first to score!","最初の記録を残そう！");
    string TRetry=>L("연결 실패 · 탭을 눌러 재시도","Offline. Tap a tab to retry.","接続失敗。タブを押して再試行");
    string TMyHam=>L("내 햄찌","My hamster","マイハム");
    string TBoard=>L("햄찌 랭킹","Rankings","ランキング");
    string TSave=>L("저장","Save","保存");
    string TRefreshRanks=>L("새로고침","Refresh","更新");
    string TName=>L("공개 닉네임","Public nickname","公開ニックネーム");
    string TRandom=>L("랜덤","Random","おまかせ");
    string THint=>L("한글 · 영어 · 일본어 · 숫자 2~10자","2–10 letters or numbers (KO, EN, JA)","韓国語・英語・日本語・数字で2〜10文字");
    string TLocked=>L("잠김","Locked","未解放");
    (string name,string bio) HamInfo(int i){var info=DefaultHam(i);if(petNames[i]!=null)info.name=petNames[i];return info;}
    (string name,string bio) DefaultHam(int i)=>i switch {
        0=>(L("새싹이","Sprout","ふたば"),L("기분이 좋으면 머리 위 새싹이 쫑긋해요.","That little sprout perks up with joy.","うれしいと頭の芽がピンと立つよ。")),
        1=>(L("쫑긋이","Pip","ぴょこ"),L("긴 귀로 씨앗 봉지 소리를 제일 먼저 들어요.","First to hear the seed bag rustle.","長い耳で種の袋の音に真っ先に気づくよ。")),
        2=>(L("찡긋이","Wink","ウィンク"),L("윙크를 하면 장난칠 준비가 끝났다는 뜻이에요.","A wink means a prank is coming!","ウィンクはいたずらの合図だよ。")),
        3=>(L("홍시","Rosie","もも"),L("칭찬을 들으면 두 손을 모으고 볼을 붉혀요.","Paws together, cheeks pink at every compliment.","ほめられると手を合わせて照れちゃうよ。")),
        4=>(L("빵실이","Mochi","ぷく"),L("왼쪽 볼엔 간식, 오른쪽 볼엔 비상 간식!","Snacks on the left, backup snacks on the right!","左のほっぺにおやつ、右には予備のおやつ！")),
        5=>(L("꾸벅이","Dozy","うとうと"),L("낮잠에서 깨면 잘 곳부터 다시 찾아요.","Wakes up to find a new nap spot.","お昼寝から起きたら次の寝床を探すよ。")),
        6=>(L("똘똘이","Specs","めがね"),L("친구들이 숨긴 씨앗 위치를 다 기억해요.","Remembers every secret seed stash.","みんなが種を隠した場所を覚えているよ。")),
        7=>(L("리봉이","Ruby","リボン"),L("매일 아침 빨간 리본을 직접 묶어요.","Ties a perfect red bow every morning.","毎朝自分で赤いリボンを結ぶよ。")),
        8=>(L("뭉게","Puff","もふ"),L("폭신한 볼에 친구들이 기대어 잠들어요.","Friends nap on those fluffy cheeks.","ふわふわのほっぺはみんなの枕だよ。")),
        9=>(L("하늘이","Halo","そら"),L("작은 날개로 잠든 친구들에게 부채질해 줘요.","Tiny wings fan sleepy friends.","小さな羽で眠る仲間をあおいでくれるよ。")),
        10=>(L("왕밤이","King Chestnut","マロン王"),L("가장 큰 씨앗은 가장 작은 친구에게 양보해요.","Saves the biggest seed for the tiniest friend.","一番大きな種を一番小さな仲間に譲るよ。")),
        _=>("","")
    };
    string TAll=>L("전체","All time","歴代");
    string TWeek=>L("이번 주","This week","今週");
    string TReset=>L("월요일 0시 갱신 · 한국 시간","Resets Mondays at 00:00 KST","毎週月曜 0時更新（日本時間）");
    string TTop=>L("역대 최고 점수 100명","Top 100 of all time","歴代トップ100");
    string THam=>L("햄찌","Hamster","ハムちゃん");
    string TPrev=>L("이전","Prev","前");
    string TTitle=>L("햄찌가 한가득","Hamster Pile!","ハムちゃんがいっぱい！");
    string TLanguage=>L("한국어","English","日本語");
}
