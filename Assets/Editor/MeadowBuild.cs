using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
public static class MeadowBuild {
    public static void Build(){
        Directory.CreateDirectory("Assets/Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/MeadowMaterial.mat");
        if(!mat){mat=new Material(Shader.Find("Standard"));AssetDatabase.CreateAsset(mat,"Assets/MeadowMaterial.mat");}
        new GameObject("Meadow Game").AddComponent<MeadowGame>().baseMaterial=mat;
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Meadow.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Meadow.unity",true)};
        ConfigureAxes();
        PlayerSettings.companyName="District";PlayerSettings.productName="Meadow Rescue";
        PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.WSA,ScriptingImplementation.IL2CPP);
        EditorUserBuildSettings.wsaArchitecture="x64";
        EditorUserBuildSettings.wsaUWPBuildType=WSAUWPBuildType.D3D;
        var args=Environment.GetCommandLineArgs();int i=Array.IndexOf(args,"-customBuildPath");
        string output=i>=0&&i+1<args.Length?args[i+1]:"build/WSAPlayer";
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Meadow.unity"},locationPathName=output,target=BuildTarget.WSAPlayer,options=BuildOptions.None});
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("UWP build failed: "+report.summary.result);
    }
    static void ConfigureAxes(){
        var objects=AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/InputManager.asset");
        if(objects.Length==0)throw new Exception("InputManager unavailable");
        var so=new SerializedObject(objects[0]);var axes=so.FindProperty("m_Axes");
        AddAxis(axes,"LookX",3);AddAxis(axes,"LookY",4);so.ApplyModifiedPropertiesWithoutUndo();
    }
    static void AddAxis(SerializedProperty axes,string name,int axis){
        for(int i=0;i<axes.arraySize;i++)if(axes.GetArrayElementAtIndex(i).FindPropertyRelative("m_Name").stringValue==name)return;
        int n=axes.arraySize;axes.InsertArrayElementAtIndex(n);var a=axes.GetArrayElementAtIndex(n);
        a.FindPropertyRelative("m_Name").stringValue=name;
        foreach(var p in new[]{"negativeButton","positiveButton","altNegativeButton","altPositiveButton","descriptiveName","descriptiveNegativeName"})a.FindPropertyRelative(p).stringValue="";
        a.FindPropertyRelative("gravity").floatValue=0;a.FindPropertyRelative("dead").floatValue=.2f;a.FindPropertyRelative("sensitivity").floatValue=1;
        a.FindPropertyRelative("snap").boolValue=false;a.FindPropertyRelative("invert").boolValue=false;
        a.FindPropertyRelative("type").intValue=2;a.FindPropertyRelative("axis").intValue=axis;a.FindPropertyRelative("joyNum").intValue=0;
    }
}
