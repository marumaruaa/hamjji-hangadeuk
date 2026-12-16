using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class Make {
    [MenuItem("Ham/Build Windows")]
    public static void Build(){
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var cam=new GameObject("Game",typeof(Camera),typeof(HamGame)).GetComponent<Camera>();
        cam.orthographic=true;
        cam.clearFlags=CameraClearFlags.SolidColor;
        string path="Assets/Ham.unity";
        EditorSceneManager.SaveScene(scene,path);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
        PlayerSettings.productName="햄찌가 한가득";
        PlayerSettings.companyName="HamPocket";
        PlayerSettings.defaultScreenWidth=450;
        PlayerSettings.defaultScreenHeight=800;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
        AssetDatabase.SaveAssets();
        var report=BuildPipeline.BuildPlayer(new[]{path},"Build/Hamster.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
    }
}
