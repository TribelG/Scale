using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
[InitializeOnLoad] public static class EquipmentBridge {
 static EquipmentBridge(){EditorApplication.delayCall+=Apply;}
 static void Apply(){string request="../equipment-request.txt";if(!File.Exists(request))return;if(EditorApplication.isPlayingOrWillChangePlaymode){EditorApplication.isPlaying=false;EditorApplication.delayCall+=Apply;return;}try{string mode=File.ReadAllText(request);File.Delete(request);EditorSceneManager.SaveOpenScenes();EquipmentSetup.Prepare();File.WriteAllText("../equipment-result.txt","PREPARED");if(mode.Contains("check"))EquipmentCheck.Run();}catch(System.Exception e){Debug.LogException(e);File.WriteAllText("../equipment-result.txt",e.ToString());}}
}

