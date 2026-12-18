using UnityEngine;

public partial class HamGame {
    enum MiniGame { Merge, ComingSoon }
    readonly MiniGame[] games={MiniGame.Merge,MiniGame.ComingSoon};
    int GameRows=>(games.Length+1)/2;
    float PickerHeight=>150+GameRows*178;
    float PickerTop=>400-PickerHeight/2;
    Rect GameCard(int i)=>new Rect(39+192*(i%2),PickerTop+73+178*(i/2),180,166);
    Rect PickerBack=>new Rect(119,PickerTop+PickerHeight-69,212,51);

    void GamePickerInput(){
        if(Input.GetKeyDown(KeyCode.Escape)){pressed=-1;page=Page.Home;return;}
        int hit=PickerBack.Contains(pointer)?games.Length:-1;
        for(int i=0;i<games.Length;i++)
            if(games[i]!=MiniGame.ComingSoon&&GameCard(i).Contains(pointer))hit=i;
        if(Input.GetMouseButtonDown(0))pressed=hit;
        if(!Input.GetMouseButtonUp(0))return;
        int choice=pressed;pressed=-1;
        if(choice<0||choice!=hit)return;
        Sound("Tap",.34f);
        if(choice==games.Length){page=Page.Home;return;}
        switch(games[choice]){
            case MiniGame.Merge: ResetGame();break;
        }
    }

    void DrawGamePicker(){
        float top=PickerTop;
        Box(24,top+6,402,PickerHeight,0x26132e,30,.23f);
        Box(24,top,402,PickerHeight,PanelColor,30);
        Label(34,top+12,382,52,L("어떤 놀이를 할까요?","What shall we play?","何して遊ぶ？"),23,InkColor);
        for(int i=0;i<games.Length;i++){
            var r=GameCard(i);
            float x=r.x,y=r.y+(pressed==i?3:0);
            Box(x,y,180,166,games[i]==MiniGame.ComingSoon?SoftColor:ActionColor,21);
            Box(x+4,y+4,172,158,CardColor,17);
            switch(games[i]){
                case MiniGame.Merge:
                    Box(x+9,y+9,162,88,0xffdc9e,13);
                    Pic(0,x+51,y+54,32,12,Bowl.Ball.Face.Happy);
                    Pic(0,x+129,y+54,32,-12,Bowl.Ball.Face.Happy);
                    Box(x+80,y+43,20,20,white,10);
                    Box(x+83,y+51,14,4,0xc67439,2);
                    Box(x+88,y+46,4,14,0xc67439,2);
                    Label(x+4,y+98,172,32,L("햄찌 합치기","Hammy Merge","ハム合体"),19,InkColor);
                    Label(x+5,y+129,170,25,TBest+"  "+best.ToString("N0"),15,AccentColor);
                    break;
                case MiniGame.ComingSoon:
                    Box(x+9,y+9,162,88,0x9be3df,13);
                    SkyCloud(x+41,y+70,.42f);
                    SkyCloud(x+135,y+38,.35f);
                    BalloonGift(x+90,y+53,.88f);
                    Label(x+4,y+98,172,32,L("새로운 놀이","New Game","新しい遊び"),18,InkColor);
                    Label(x+5,y+129,170,25,L("준비 중","Coming Soon","準備中"),15,AccentColor);
                    break;
            }
        }
        var b=PickerBack;
        Chip(b.x,b.y+(pressed==games.Length?3:0),b.width,b.height,TBack);
    }
}
