using System;
using System.IO;
using System.Collections;
using UnityEngine;

public partial class HamGame {
    enum Studio { Closed, Choose, Pose, Capture, Preview, Album, Delete }
    Studio studio;
    const int AlbumLimit=30;
    bool groupPhoto,invited;
#if UNITY_IOS && !UNITY_EDITOR
    bool exporting;
#endif
    float studioStart;
    int photoIndex,invitation;
    Texture2D photo;
    string photoNote="",photoCaption="";
    string[] photoFiles=Array.Empty<string>();
    string PhotoDir=>Path.Combine(Application.persistentDataPath,"HamPhotos");
    string AlbumTitle=>L("추억 앨범","Memories","思い出アルバム");
    string StudioTitle=>HamInfo(7).name+L("의 사진관","’s Studio","の写真館");
    bool PhotoScene=>studio==Studio.Pose||studio==Studio.Capture;
    Rect StudioKey(bool album)=>new Rect(album?230:69,601,151,52);
    Rect PhotoKey(int i)=>new Rect(66,366+66*i,318,54);
    Rect PhotoBottom(bool right)=>new Rect(right?231:39,684,180,56);
    Rect PhotoArrow(int side)=>new Rect(200+side*157,586,50,50);
    Rect PhotoClose=>new Rect(365,34,50,50);
    string PhotoError=>L("사진을 처리할 수 없어요.","Photo unavailable.","写真を処理できません。");
    string AlbumFull=>L("앨범이 가득 찼어요. 사진을 먼저 지워 주세요.","Album full. Delete a photo first.","アルバムがいっぱいです。");
    void ClearPhoto(){
        if(photo)Destroy(photo);
        photo=null;
    }
    void OnDisable(){
        EndRoyal();
        if(dreamMusic)dreamMusic.Stop();
        dreaming=false;
        ClearPhoto();
        studio=Studio.Closed;
    }
    void OpenStudio(bool offer=false){
        if(!HasIntro(7))return;
        EnsureVillage();
        invited=offer;
        invitation=UnityEngine.Random.Range(0,3);
        studio=Studio.Choose;
        photoNote="";
        infoUntil=0;
        pressedPet=null;
        Sound("Tap",.28f);
    }
    bool IndexPhotos(){
        try{
            Directory.CreateDirectory(PhotoDir);
            photoFiles=Directory.GetFiles(PhotoDir,"shot_*.jpg");
            Array.Sort(photoFiles,StringComparer.Ordinal);
            Array.Reverse(photoFiles);
            return true;
        }catch(Exception){photoNote=PhotoError;return false;}
    }
    void OpenAlbum(int index=0){
        if(!HasIntro(7))return;
        ClearPhoto();photoNote="";photoCaption="";
        studio=Studio.Album;
        photoFiles=Array.Empty<string>();
        if(!IndexPhotos()||photoFiles.Length==0)return;
        photoIndex=Mathf.Clamp(index,0,photoFiles.Length-1);
        try{
            string file=photoFiles[photoIndex];
            var parts=Path.GetFileNameWithoutExtension(file).Split('_');
            var date=DateTime.ParseExact(parts[1],"yyyyMMddHHmmssfff",System.Globalization.CultureInfo.InvariantCulture);
            photoCaption=MapName((Theme)int.Parse(parts[2]))+"   "+date.ToString("yyyy.MM.dd  HH:mm");
            photo=new Texture2D(2,2,TextureFormat.RGB24,false);
            if(!photo.LoadImage(File.ReadAllBytes(file),true))throw new InvalidDataException();
        }catch(Exception){ClearPhoto();photoNote=PhotoError;}
    }
    void ExitStudio(){
        if(studio==Studio.Delete){studio=Studio.Album;return;}
        ClearPhoto();
        if(PhotoScene||studio==Studio.Preview){OpenStudio(invited);return;}
        studio=Studio.Closed;pressed=-1;
    }
    void StudioInput(){
#if UNITY_IOS && !UNITY_EDITOR
        if(exporting){
            int result=HamPhotoStatus();
            if(result==0)return;
            exporting=false;
            photoNote=result==1?L("사진 앱에 저장했어요!","Saved to Photos!","写真に保存しました！"):
                L("사진 추가 권한과 저장 공간을 확인해 주세요.","Check Photos access and storage.","写真の追加権限と空き容量を確認してください。");
            return;
        }
#endif
        if(!HasIntro(7)){ClearPhoto();studio=Studio.Closed;return;}
        if(studio==Studio.Capture)return;
        if(Input.GetKeyDown(KeyCode.Escape)){ExitStudio();return;}
        if(studio==Studio.Pose){
            if(Time.unscaledTime-studioStart>=(groupPhoto?3f:.12f)){
                studio=Studio.Capture;
                StartCoroutine(CaptureRoom());
            }
            return;
        }
        if(!Input.GetMouseButtonUp(0))return;
        if(studio==Studio.Choose){
            if(PhotoKey(2).Contains(pointer)){ExitStudio();return;}
            if(!PhotoKey(0).Contains(pointer)&&!PhotoKey(1).Contains(pointer))return;
            groupPhoto=PhotoKey(1).Contains(pointer);
            studioStart=Time.unscaledTime;studio=Studio.Pose;photoNote="";
            return;
        }
        if(studio==Studio.Delete){
            if(PhotoKey(1).Contains(pointer))studio=Studio.Album;
            else if(PhotoKey(0).Contains(pointer)){
                try{File.Delete(photoFiles[photoIndex]);OpenAlbum(photoIndex);}
                catch(Exception){studio=Studio.Album;photoNote=PhotoError;}
            }
            return;
        }
        if(PhotoClose.Contains(pointer)){ClearPhoto();studio=Studio.Closed;return;}
        if(studio==Studio.Album){
            if(photoFiles.Length==0)return;
            foreach(int side in new[]{-1,1})if(PhotoArrow(side).Contains(pointer)){
                OpenAlbum((photoIndex+side+photoFiles.Length)%photoFiles.Length);return;
            }
            if(PhotoBottom(false).Contains(pointer))studio=Studio.Delete;
            if(photo&&PhotoBottom(true).Contains(pointer))ExportPhoto();
            return;
        }
        if(PhotoBottom(false).Contains(pointer)){ExitStudio();return;}
        if(PhotoBottom(true).Contains(pointer)&&photo){
            if(!IndexPhotos())return;
            if(photoFiles.Length>=AlbumLimit){photoNote=AlbumFull;return;}
            try{
                File.WriteAllBytes(Path.Combine(PhotoDir,shotName),photo.EncodeToJPG(95));
                OpenAlbum();
                photoNote=L("추억 앨범에 저장했어요!","Saved to Memories!","アルバムに保存しました！");
            }catch(Exception){photoNote=PhotoError;}
        }
    }
    string shotName;
    IEnumerator CaptureRoom(){
        yield return new WaitForEndOfFrame();
        if(studio!=Studio.Capture)yield break;
        try{
            int x0=Mathf.CeilToInt(left),y0=Mathf.CeilToInt(Screen.height-top-(RoomTop+600)*scale);
            int width=Mathf.FloorToInt(left+450*scale)-x0,height=Mathf.FloorToInt(Screen.height-top-RoomTop*scale)-y0;
            if(x0<0||y0<0||width<1||height<1||x0+width>Screen.width||y0+height>Screen.height)
                throw new InvalidOperationException();
            photo=new Texture2D(width,height,TextureFormat.RGB24,false);
            photo.ReadPixels(new Rect(x0,y0,width,height),0,0,false);
            photo.Apply(false);
            var now=DateTime.Now;
            shotName="shot_"+now.ToString("yyyyMMddHHmmssfff",System.Globalization.CultureInfo.InvariantCulture)+"_"+(int)CurrentMap+".jpg";
            photoCaption=MapName(CurrentMap)+"   "+now.ToString("yyyy.MM.dd  HH:mm");
            studio=Studio.Preview;studioStart=Time.unscaledTime;
            Sound("Tap",.6f,1.65f);
            StartCoroutine(ShutterClick());
        }catch(Exception){ClearPhoto();studio=Studio.Choose;photoNote=PhotoError;}
    }
    IEnumerator ShutterClick(){
        yield return new WaitForSecondsRealtime(.075f);
        Sound("Tap",.36f,.85f);
    }
    void DrawPhotoGroup(){
        float u=Mathf.SmoothStep(0,1,(Time.unscaledTime-studioStart)/1.5f);
        int total=room.pets.Count+(HasAlien?1:0);
        int cols=total<=6?3:4,rows=(total+cols-1)/cols;
        for(int i=0;i<total;i++){
            int row=i/cols,count=Mathf.Min(cols,total-row*cols);
            var p=i<room.pets.Count?room.pets[i]:null;
            float xPos=Mathf.Lerp(p==null?alienPos.x:p.x,225+(i%cols-(count-1)*.5f)*99,u);
            float yPos=RoomTop+Mathf.Lerp(p==null?alienPos.y:p.y,372+(row-(rows-1)*.5f)*97,u);
            float r=Mathf.Lerp(p==null?25:p.radius,42,u);
            Box(xPos-r*.8f,yPos+r*.8f,r*1.6f,10,0x462d42,5,.18f);
            if(p==null)AlienArt(xPos,yPos,r,true);
            else Pic(p.id,xPos,yPos,r,(i%3-1)*6*u,u<1||p.id==7?Bowl.Ball.Face.Open:Bowl.Ball.Face.Happy);
        }
    }
    void DrawStudio(){
        var screen=FullScreenRect;
        var previous=room;
        room=village;
        try{DrawRoom(true);}finally{room=previous;}
        float elapsed=Time.unscaledTime-studioStart;
        if(PhotoScene){
            if(groupPhoto&&studio==Studio.Pose){
                Box(167,152,116,80,PanelColor,36);
                Label(167,152,116,80,Mathf.Max(1,3-(int)elapsed).ToString(),41,AccentColor);
            }
            return;
        }
        Box(screen.x,screen.y,screen.width,screen.height,0x251a30,0,.45f);
        void Key(Rect r,string s,bool active=false)=>Chip(r.x,r.y,r.width,r.height,s,active);
        if(studio==Studio.Choose||studio==Studio.Delete){
            bool del=studio==Studio.Delete;
            Box(39,154,372,452,OutlineColor,34);
            Box(42,157,366,443,PanelColor,31);
            Label(56,172,338,43,del?AlbumTitle:StudioTitle,24,InkColor);
            Pic(7,225,263,43);
            string prompt=del?L("앨범에서 이 사진을 지울까요?","Delete this photo from Memories?","この写真をアルバムから消しますか？"):
                !invited?L("어떤 사진을 찍을까요?","Choose a photo style!","どんな写真を撮る？"):
                invitation==0?L("집사님! 사진 한 장 찍어 줄까?","Can I take a photo?","写真を撮ってあげようか？"):
                invitation==1?L("우리 다 같이 사진 찍자!","Let's pose together!","みんなで写真を撮ろう！"):
                L("오늘의 추억을 남겨 볼까?","Capture this moment?","今日の思い出を残そうか？");
            Label(54,312,342,42,prompt,18,InkColor);
            Key(PhotoKey(0),del?L("사진 삭제","Delete photo","写真を削除"):L("자연스럽게 찍기","Candid photo","自然な一枚"),!del);
            Key(PhotoKey(1),del?L("취소","Cancel","キャンセル"):L("다 같이 찍기","Group photo","集合写真"));
            if(!del)Key(PhotoKey(2),L("다음에 찍기","Maybe later","また今度"));
            Label(56,554,338,34,photoNote,15,AccentColor);
            return;
        }
        bool album=studio==Studio.Album;
        Box(23,17,404,759,OutlineColor,30);
        Box(26,20,398,750,PanelColor,28);
        Label(70,35,286,48,album?AlbumTitle:StudioTitle,23,InkColor);
        Key(PhotoClose,"X");
        Box(42,98,366,474,white,14);
        if(photo){
            GUI.DrawTexture(new Rect(60,112,330,440),photo,ScaleMode.ScaleToFit);
        }else if(album&&photoFiles.Length==0){
            Pic(7,225,275,66);
            Label(53,358,344,56,L("사진관에서 첫 추억을 남겨 봐요!","Take your first photo in the studio!","写真館で最初の一枚を撮ろう！"),17,InkColor);
        }
        if(!album||photoFiles.Length>0){
            Label(98,580,254,30,photoCaption,15,InkColor);
            if(album){
                Key(PhotoArrow(-1),"<");Key(PhotoArrow(1),">");
                Label(100,609,250,30,(photoIndex+1)+" / "+photoFiles.Length+"   ·   "+L("최대 30장","30 max","最大30枚"),14,InkColor);
            }
            Key(PhotoBottom(false),album?L("삭제","Delete","削除"):L("다시 찍기","Retake","撮り直す"));
            string exportLabel=L("사진 앱에 저장","Save to Photos","写真に保存");
#if !UNITY_IOS || UNITY_EDITOR
            exportLabel=L("파일 위치","Show file","ファイルの場所");
#endif
            Key(PhotoBottom(true),album?exportLabel:L("앨범에 저장","Save to album","アルバムに保存"),true);
        }
        Label(40,641,370,36,photoNote,15,AccentColor);
        if(!album&&elapsed<.2f)Box(screen.x,screen.y,screen.width,screen.height,white,0,.45f*(1-elapsed/.2f));
    }
#if UNITY_IOS && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")] static extern void HamSavePhoto(string path);
    [System.Runtime.InteropServices.DllImport("__Internal")] static extern int HamPhotoStatus();
#endif
    void ExportPhoto(){
#if UNITY_IOS && !UNITY_EDITOR
        exporting=true;photoNote=L("저장 중…","Saving…","保存中…");
        HamSavePhoto(photoFiles[photoIndex]);
#elif UNITY_EDITOR
        UnityEditor.EditorUtility.RevealInFinder(photoFiles[photoIndex]);
#else
        Application.OpenURL(new Uri(PhotoDir).AbsoluteUri);
#endif
    }
}
