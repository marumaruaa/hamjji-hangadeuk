using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class IOSRelease {
    [MenuItem("Ham/Check iOS Settings")]
    public static void Check(){
        var ios=NamedBuildTarget.iOS;
        string id=PlayerSettings.GetApplicationIdentifier(ios);
        string version=PlayerSettings.bundleVersion;
        string build=PlayerSettings.iOS.buildNumber;
        Debug.Log($"iOS settings: {id}, {version} ({build}), iOS {PlayerSettings.iOS.targetOSVersionString}, {PlayerSettings.defaultInterfaceOrientation}");
        if(id!="com.hampocket.hamjjihangadeuk")
            throw new BuildFailedException("Check the iOS bundle ID against the registered App ID.");
        if(!Version.TryParse(version,out _)||!int.TryParse(build,out var number)||number<1)
            throw new BuildFailedException("Check the release version and build number.");
        if(PlayerSettings.defaultInterfaceOrientation!=UIOrientation.Portrait||
           PlayerSettings.GetScriptingBackend(ios)!=ScriptingImplementation.IL2CPP||
           PlayerSettings.iOS.sdkVersion!=iOSSdkVersion.DeviceSDK)
            throw new BuildFailedException("Expected portrait, IL2CPP and the iOS device SDK.");
        if(!EditorBuildSettings.scenes.Any(s=>s.enabled&&s.path=="Assets/Ham.unity"&&File.Exists(s.path)))
            throw new BuildFailedException("Enable Assets/Ham.unity in Build Settings.");
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/HamAppIcon.png");
        if(!icon||icon.width!=1024||icon.height!=1024)
            throw new BuildFailedException("Check the 1024 x 1024 app icon.");
        Debug.Log("iOS project settings OK. Apple registration, signing and store services require separate verification.");
    }

    [MenuItem("Ham/Export iOS Xcode Project")]
    public static void Export(){
        Check();
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.iOS)
            throw new BuildFailedException("Switch the active build profile to iOS or pass -buildTarget iOS.");
        string path="Build/iOS-"+PlayerSettings.iOS.buildNumber;
        if(Directory.Exists(path)&&Directory.EnumerateFileSystemEntries(path).Any())
            throw new BuildFailedException("Export already exists: "+path+". Preserve it or select a new build number.");
        var report=BuildPipeline.BuildPlayer(new[]{"Assets/Ham.unity"},path,BuildTarget.iOS,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)
            throw new BuildFailedException("iOS export failed: "+report.summary.result);
    }
}
