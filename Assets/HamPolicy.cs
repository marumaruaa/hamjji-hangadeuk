using UnityEngine;

public partial class HamGame {
    bool policyOpen;
    int policyPage;
    string[] policySections;
    void OpenPolicy(){
        var file=Resources.Load<TextAsset>("Privacy"+(JP?"Ja":EN?"En":"Ko"));
        policySections=file.text.Trim().Replace("\r","").Split(new[]{"\n# "},System.StringSplitOptions.None);
        policyPage=1;policyOpen=true;pressed=-1;
    }
    Rect PolicyControl(int i)=>i switch {
        0=>new Rect(31,685,88,58),
        1=>new Rect(331,685,88,58),
        2=>new Rect(130,685,190,58),
        3=>new Rect(36,604,184,53),
        _=>new Rect(230,604,184,53)
    };
    void PolicyInput(){
        if(Input.GetKeyDown(KeyCode.Escape)){policyOpen=false;pressed=-1;return;}
        int hit=-1;
        for(int i=0;i<5;i++)if(PolicyControl(i).Contains(pointer))hit=i;
        if(Input.GetMouseButtonDown(0))pressed=hit;
        if(!Input.GetMouseButtonUp(0))return;
        int choice=pressed;pressed=-1;
        if(choice<0||choice!=hit)return;
        Sound("Tap",.34f);
        if(choice<2)policyPage=Mathf.Clamp(policyPage+(choice==0?-1:1),1,policySections.Length-1);
        else if(choice==2)policyOpen=false;
        else if(choice==3){
            if(policyPage==7)Application.OpenURL("https://unity.com/legal/privacy-policy");
            else Application.OpenURL("mailto:"+FeedbackEmail+"?subject="+System.Uri.EscapeDataString(L("개인정보 문의","Privacy request","個人情報のお問い合わせ")));
        }else if(policyPage==7)Application.OpenURL("https://policies.google.com/privacy");
        else policyPage=policySections.Length-1;
    }
    void DrawPolicy(){
        Box(14,39,422,728,OutlineColor,34);
        Box(17,42,416,722,PanelColor,31);
        var header=policySections[0].Split('\n');
        Label(30,55,390,42,header[0],24,InkColor);
        Label(28,98,394,32,JP?header[1].Substring(header[1].IndexOf('·')+1).Trim():header[1],14,InkColor);
        var section=policySections[policyPage];
        int split=section.IndexOf('\n');
        Box(30,146,390,442,CardColor,22);
        Label(46,159,358,44,section.Substring(0,split),20,AccentColor);
        string body=section.Substring(split+1);
        float offset=0;
        if(JP&&body.StartsWith("조정훈\n")){
            Label(50,214,350,32,"조정훈",19,InkColor);
            body=body.Substring(body.IndexOf('\n')+1);
            offset=38;
        }
        var content=new GUIContent(body.Replace("\n","\n\n"));
        var style=new GUIStyle{font=font,
            fontSize=JP?17:19,wordWrap=true,alignment=TextAnchor.UpperLeft};
        style.normal.textColor=C(InkColor);
        while(style.fontSize>11&&style.CalcHeight(content,350)>355-offset)style.fontSize--;
        GUI.Label(new Rect(50,214+offset,350,357-offset),content,style);
        void Btn(int i,string title,bool active=false){
            Rect r=PolicyControl(i);Chip(r.x,r.y,r.width,r.height,title,active);
        }
        if(policyPage==7){Btn(3,"Unity");Btn(4,"Google");}
        else{Btn(3,L("메일로 문의","Email us","メールで相談"));Btn(4,L("연락처","Contact","連絡先"));}
        if(policyPage>1)Btn(0,"<");
        if(policyPage<policySections.Length-1)Btn(1,">");
        Btn(2,TBack+"  "+policyPage+" / "+(policySections.Length-1),true);
    }
}
