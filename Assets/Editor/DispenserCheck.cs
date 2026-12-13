using UnityEngine;
using UnityEditor;
using System.IO;
using System.Reflection;
[InitializeOnLoad]public static class DispenserCheck{
 static int stage;static double start;static float time;static InteractableCube large,small;static bool seenDrop;
 static DispenserCheck(){if(SessionState.GetBool("DispenserBuild",false))EditorApplication.update+=BuildReady;if(SessionState.GetBool("DispenserCheck",false)){EditorApplication.update+=Tick;start=EditorApplication.timeSinceStartup;}}
 public static void Run(){stage=0;seenDrop=false;DispenserSetup.Prepare();SessionState.SetBool("DispenserCheck",true);start=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;EditorApplication.EnterPlaymode();}
 static void Tick(){try{if(!EditorApplication.isPlaying||EditorApplication.isCompiling||EditorApplication.timeSinceStartup-start<3)return;
 if(stage==0){typeof(GameFlow).GetMethod("SetPage",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(GameFlow.Instance,new object[]{"Game"});large=GameObject.Find("giga cube").GetComponent<InteractableCube>();small=GameObject.Find("mini cube").GetComponent<InteractableCube>();var pool=Object.FindFirstObjectByType<AcidPool>();large.transform.position=pool.transform.position;small.transform.position=pool.transform.position+Vector3.forward*3;pool.StartCoroutine(AcidBreakup.Run(large,pool.fragmentMaterial,()=>{}));pool.StartCoroutine(AcidBreakup.Run(small,pool.fragmentMaterial,()=>{}));time=Time.time;stage=1;}
 else{if(!small.IsDissolving&&small.transform.position.y>5.5f&&small.transform.position.y<13)seenDrop=true;if(Time.time-time>10){if(large.gameObject.activeSelf)throw new System.Exception("Blocker respawned");if(!seenDrop)throw new System.Exception("Did not observe falling cube in chute: position="+small.transform.position+" dissolving="+small.IsDissolving+"");if(small.IsDissolving||small.transform.position.y>1.2f)throw new System.Exception("Replacement cube did not land");File.WriteAllText("../dispenser-check.txt","PASS: blocker stays removed, replacement visibly falls through chute and lands on floor.");Finish();}}
 }catch(System.Exception e){Debug.LogException(e);File.WriteAllText("../dispenser-check.txt",e.ToString());Finish();}}
 static void Finish(){SessionState.SetBool("DispenserCheck",false);EditorApplication.update-=Tick;EditorApplication.ExitPlaymode();SessionState.SetBool("DispenserBuild",true);EditorApplication.update+=BuildReady;}
 static void BuildReady(){if(EditorApplication.isPlayingOrWillChangePlaymode)return;EditorApplication.update-=BuildReady;SessionState.SetBool("DispenserBuild",false);if(!File.ReadAllText("../dispenser-check.txt").StartsWith("PASS")){if(Application.isBatchMode)EditorApplication.Exit(1);return;}var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Blockout.unity"},locationPathName="Builds/WindowsMenu/Scale.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});File.WriteAllText("../dispenser-build-result.txt",report.summary.result.ToString());if(Application.isBatchMode)EditorApplication.Exit(0);}
}


