#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>Imports weighted Humanoid FBX characters from Assets/Art/Characters/FBX.</summary>
public static class CricketFbxAssetPipeline
{
    private const string FbxFolder = "Assets/Art/Characters/FBX";
    private const string PrefabFolder = "Assets/Art/Characters/Prefabs";
    private const string ControllerFolder = "Assets/Art/Characters/Controllers";

    [MenuItem("RealCricket3D/Import Rigged FBX Characters")]
    public static void ImportRiggedCharacters()
    {
        EnsureFolder("Assets/Art"); EnsureFolder("Assets/Art/Characters");
        EnsureFolder(FbxFolder); EnsureFolder(PrefabFolder); EnsureFolder(ControllerFolder);
        string[] guids = AssetDatabase.FindAssets("t:Model", new[] { FbxFolder });
        int imported = 0, skipped = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase)) continue;
            GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (source == null) { Debug.LogWarning("[Cricket FBX] Cannot load: " + path); skipped++; continue; }
            bool hasWeightedRig = source.GetComponentsInChildren<SkinnedMeshRenderer>(true).Any(x =>
                x != null && x.sharedMesh != null && x.bones != null && x.bones.Length > 0 && x.sharedMesh.bindposes.Length > 0);
            if (!hasWeightedRig) { Debug.LogWarning("[Cricket FBX] Skipped static/unweighted model: " + path); skipped++; continue; }
            ModelImporter modelImporter = AssetImporter.GetAtPath(path) as ModelImporter;
            if (modelImporter == null) { skipped++; continue; }
            modelImporter.animationType = ModelImporterAnimationType.Human;
            modelImporter.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            modelImporter.importAnimation = true;
            modelImporter.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            modelImporter.importCameras = false; modelImporter.importLights = false;
            modelImporter.optimizeGameObjects = false; modelImporter.globalScale = 1f;
            AssetDatabase.WriteImportSettingsIfDirty(path);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            source = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (source == null) { skipped++; continue; }
            Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>()
                .FirstOrDefault(x => x != null && x.isValid && x.isHuman);
            GameObject instance = PrefabUtility.InstantiatePrefab(source) as GameObject;
            if (instance == null) { skipped++; continue; }
            Animator animator = instance.GetComponent<Animator>();
            if (animator == null) animator = instance.AddComponent<Animator>();
            animator.avatar = avatar; animator.applyRootMotion = false;
            instance.name = Path.GetFileNameWithoutExtension(path);
            if (instance.GetComponent<CricketHumanoidAnimationBridge>() == null) instance.AddComponent<CricketHumanoidAnimationBridge>();
            if (instance.GetComponent<CricketProceduralPlayerAnimation>() == null) instance.AddComponent<CricketProceduralPlayerAnimation>();
            AnimationClip[] clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .Where(x => x != null && !x.name.StartsWith("__preview__", System.StringComparison.OrdinalIgnoreCase)).ToArray();
            if (clips.Length > 0)
            {
                string controllerPath = ControllerFolder + "/" + instance.name + "_Animator.controller";
                if (AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) != null)
                    AssetDatabase.DeleteAsset(controllerPath);
                AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
                AnimatorStateMachine machine = controller.layers[0].stateMachine;
                bool first = true;
                foreach (AnimationClip clip in clips)
                {
                    if (clip == null) continue;
                    AnimatorState state = machine.AddState(clip.name);
                    state.motion = clip;
                    if (first) { machine.defaultState = state; first = false; }
                }
                AddActionAlias(machine, clips, "Idle", new[] { "idle", "stand", "wait" });
                AddActionAlias(machine, clips, "Run", new[] { "run", "jog", "sprint", "locomotion" });
                AddActionAlias(machine, clips, "Batting", new[] { "bat", "hit", "swing", "shot" });
                AddActionAlias(machine, clips, "Bowling", new[] { "bowl", "throw", "delivery" });
                AddActionAlias(machine, clips, "Catch", new[] { "catch", "receive", "pickup" });
                AddActionAlias(machine, clips, "Dive", new[] { "dive", "save", "slide" });
                animator.runtimeAnimatorController = controller;
            }
            else Debug.LogWarning("[Cricket FBX] Rig imported but no embedded clips found: " + path);
            string prefabPath = PrefabFolder + "/" + instance.name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            Object.DestroyImmediate(instance); imported++;
            Debug.Log("[Cricket FBX] Created " + prefabPath + " | humanoid avatar=" + (avatar != null) + " | clips=" + clips.Length);
        }
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Cricket FBX Import", "Created " + imported + " rigged prefab(s). Skipped " + skipped + ". Static meshes without weighted bones are not accepted.", "OK");
    }
    private static void AddActionAlias(AnimatorStateMachine machine, AnimationClip[] clips,
        string stateName, string[] keywords)
    {
        AnimationClip match = clips.FirstOrDefault(clip =>
            clip != null && keywords.Any(keyword =>
                clip.name.IndexOf(keyword, System.StringComparison.OrdinalIgnoreCase) >= 0));
        if (match == null || machine.states.Any(state => state.state.name == stateName)) return;
        AnimatorState alias = machine.AddState(stateName);
        alias.motion = match;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string folder = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif