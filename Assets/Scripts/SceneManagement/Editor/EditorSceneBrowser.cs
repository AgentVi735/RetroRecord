using UnityEditor;
using UnityEditor.SceneManagement;

namespace RetroRecord.SceneManagement.Editor
{
    internal static class EditorSceneBrowser
    {
        [MenuItem("Scenes/Editor/Viany")]
        private static void OpenEditViany() => OpenScene("Assets/Scenes/Editor/Viany.unity");
        
        [MenuItem("Scenes/Rhythm Game")]
        private static void OpenRhythmGame() => OpenScene("Assets/Scenes/Rhythm Game.unity");
        
        [MenuItem("Scenes/Record Store")]
        private static void OpenRecordStore() => OpenScene("Assets/Scenes/Record Store.unity");

        private static void OpenScene(string scenePath)
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        }
    }
}