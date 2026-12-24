using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace B52Tools
{
    /// <summary>
    /// Opens the built B-52J prefab in the Editor for a look round: Unity -projectPath ... -executeMethod B52Tools.B52Open.Open
    /// (or the menu B-52J > Open the B-52). The prefab opens in prefab mode, selected and framed in the Scene view.
    /// Look only: the build (tools/build_all.sh) regenerates the prefab, so changes made here are overwritten.
    /// </summary>
    public static class B52Open
    {
        const string Prefab = "Assets/Blueprinter/Mods/B52/B52.prefab";

        [MenuItem("B-52J/Open the B-52")]
        public static void Open()
        {
            // after the Editor has finished loading: a prefab stage opened during startup can be closed again
            EditorApplication.delayCall += () =>
            {
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
                if (asset == null) { Debug.LogWarning($"B-52J: {Prefab} not found (run tools/build_all.sh)"); return; }
                var stage = PrefabStageUtility.OpenPrefab(Prefab);
                var root = stage != null ? stage.prefabContentsRoot : asset;
                Selection.activeGameObject = root;
                EditorGUIUtility.PingObject(asset);
                var sv = SceneView.lastActiveSceneView ?? EditorWindow.GetWindow<SceneView>();
                if (sv != null) { sv.Show(); sv.Focus(); sv.FrameSelected(); }
                Debug.Log("B-52J: opened " + Prefab + ". Look only: tools/build_all.sh regenerates it.");
            };
        }

        [MenuItem("B-52J/Open the weapon models folder")]
        public static void WeaponModels()
        {
            var folder = AssetDatabase.LoadAssetAtPath<Object>("Assets/Blueprinter/Mods/B52/WeaponModels");
            if (folder != null) { EditorUtility.FocusProjectWindow(); Selection.activeObject = folder; EditorGUIUtility.PingObject(folder); }
        }
    }
}
