using UnityEngine;
using System.Collections.Generic;

public partial class HamGame {
    AudioSource cafe,playing,springMusic,campMusic,oceanMusic,spaceMusic;
    readonly AudioSource[] voices=new AudioSource[8];
    readonly Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
    int musicVol,soundVol,voice;
    float nextCry,nextLand;
    AudioSource Source(){
        var a=gameObject.AddComponent<AudioSource>();
        a.playOnAwake=false;a.spatialBlend=0;
        return a;
    }
    AudioSource Music(StartupAssets assets,string id){
        var a=Source();
        assets.Add<AudioClip>("Sound/"+id,clip=>a.clip=clip);
        a.volume=0;a.loop=true;
        return a;
    }
    void InitAudio(StartupAssets assets){
        if(!GetComponent<AudioListener>())gameObject.AddComponent<AudioListener>();
        musicVol=PlayerPrefs.GetInt("musicVol",50);
        soundVol=PlayerPrefs.GetInt("soundVol",60);
        cafe=Music(assets,"Cafe");playing=Music(assets,"Play");springMusic=Music(assets,"Garden");
        campMusic=Music(assets,"Camp");
        oceanMusic=Music(assets,"Ocean");
        spaceMusic=Music(assets,"Space");
        for(int i=0;i<voices.Length;i++)voices[i]=Source();
        foreach(string id in new[]{"Tap","Drop","Land","Merge","Seed","Nibble","Squeak","Crown","Final","Over","Quack"})
            assets.Add<AudioClip>("Sound/"+id,clip=>sounds[id]=clip);
    }
    void Fade(AudioSource a,float target){
        if(!a||!a.clip)return;
        a.volume=Mathf.MoveTowards(a.volume,target,Time.unscaledDeltaTime*1.25f);
        if(a.volume>0&&!a.isPlaying)a.Play();
        if(a.volume==0&&a.isPlaying)a.Stop();
    }
    void LateUpdate(){
        float v=musicVol*.007f*(dreaming||royal==Royal.Parade?.14f:1f);
        if(dreamMusic)dreamMusic.volume=musicVol*.007f;
        Fade(cafe,CurrentMap==Theme.Home&&game==null?v:0);
        Fade(playing,CurrentMap!=Theme.Home||game==null||game.Over?0:paused?v*.35f:v);
        Fade(campMusic,!Camp||game!=null&&game.Over?0:paused?v*.35f:v);
        Fade(spaceMusic,!SpaceMap||game!=null&&game.Over?0:paused?v*.35f:v);
        Fade(oceanMusic,!Ocean||game!=null&&game.Over?0:paused?v*.35f:v);
        Fade(springMusic,!Garden||game!=null&&game.Over?0:paused?v*.35f:v);
    }
    void Sound(string id,float gain=.55f,float pitch=1){
        if(soundVol==0||!sounds.TryGetValue(id,out var clip)||!clip)return;
        var a=voices[voice++%voices.Length];
        a.clip=clip;a.pitch=pitch;a.volume=gain*soundVol*.01f;a.Play();
    }
    void ContactSound(bool cry,int level){
        if(cry){
            if(Time.time<nextCry)return;
            nextCry=Time.time+1.3f;Sound("Squeak",.24f,1.07f-.025f*level);
        }else if(Time.time>=nextLand){
            nextLand=Time.time+.15f;Sound("Land",.39f,1.18f-.05f*level);
        }
    }
    void AwardSound(){
        if(game.ateSeed)Sound("Nibble");
        if(game.lastAward>Bowl.MaxLevel)Sound("Final");
        else if(game.lastAward==Bowl.MaxLevel)Sound("Crown");
        else if(!game.ateSeed)Sound("Merge",.52f,Mathf.Pow(2,Mathf.Min(6,game.combo-1)/6f));
    }
    void VolumeButton(int i,string title,int value){
        var r=Row(i,MenuTop());
        Box(r.x,r.y,r.width,r.height,0xffdfab,25);
        Label(r.x+42,r.y,r.width-84,r.height,title+"  "+value+"%",17);
        Label(r.x,r.y,62,r.height,"-",24,berry);
        Label(r.xMax-62,r.y,62,r.height,"+",24,berry);
    }
    void VolumeChange(int i){
        int delta=pointer.x<225?-10:10;
        if(i==2)musicVol=Mathf.Clamp(musicVol+delta,0,100);
        else soundVol=Mathf.Clamp(soundVol+delta,0,100);
        PlayerPrefs.SetInt("musicVol",musicVol);PlayerPrefs.SetInt("soundVol",soundVol);
        PlayerPrefs.Save();
        if(soundVol==0)foreach(var a in voices)a.Stop();
        Sound("Tap",.36f);
    }
}
