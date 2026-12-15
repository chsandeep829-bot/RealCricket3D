using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds a runtime skinned cricket character with a real bone hierarchy and
/// weighted SkinnedMeshRenderer. This is an original procedural fallback asset;
/// authored FBX characters can replace it without changing gameplay controllers.
/// </summary>
[DisallowMultipleComponent]
public sealed class CricketSkinnedCharacter : MonoBehaviour
{
    [SerializeField] private Color kitColor = new Color(0.08f, 0.25f, 0.72f);
    [SerializeField] private bool hideLegacyPrimitiveParts = true;

    private readonly List<Transform> bones = new List<Transform>();
    private readonly List<Vector3> vertices = new List<Vector3>();
    private readonly List<Vector3> normals = new List<Vector3>();
    private readonly List<Vector2> uvs = new List<Vector2>();
    private readonly List<BoneWeight> weights = new List<BoneWeight>();
    private readonly List<int>[] triangles = { new List<int>(), new List<int>(), new List<int>(), new List<int>() };
    private Transform hips, spine, head, leftArm, rightArm, leftForearm, rightForearm, leftThigh, rightThigh, leftShin, rightShin;
    private Material[] materials;

    private void Awake()
    {
        if (GetComponent<SkinnedMeshRenderer>() != null) return;
        if (hideLegacyPrimitiveParts)
        {
            Renderer[] oldParts = GetComponentsInChildren<Renderer>(true);
            foreach (Renderer part in oldParts)
                if (part.transform != transform && part.transform.name != "Bat" && part.transform.name != "JerseyNumber") part.enabled = false;
        }
        BuildMaterials();
        BuildSkeleton();
        BuildBodyMesh();
    }

    private void BuildMaterials()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Color skin = new Color(0.56f, 0.34f, 0.22f);
        materials = new Material[4];
        materials[0] = new Material(shader) { name = "CricketKit_Runtime", color = kitColor };
        materials[1] = new Material(shader) { name = "CricketSkin_Runtime", color = skin };
        materials[2] = new Material(shader) { name = "CricketPads_Runtime", color = new Color(0.88f, 0.88f, 0.82f) };
        materials[3] = new Material(shader) { name = "CricketHelmet_Runtime", color = new Color(0.035f, 0.07f, 0.14f) };
    }

    private Transform AddBone(string boneName, Vector3 localPosition, Transform parent = null)
    {
        GameObject boneObject = new GameObject(boneName);
        Transform bone = boneObject.transform;
        bone.SetParent(parent != null ? parent : transform, false);
        bone.localPosition = parent != null
            ? parent.InverseTransformPoint(transform.TransformPoint(localPosition))
            : localPosition;
        bone.localRotation = Quaternion.identity;
        bones.Add(bone);
        return bone;
    }

    private void BuildSkeleton()
    {
        hips = AddBone("Hips", new Vector3(0f, 0.86f, 0f));
        spine = AddBone("Spine", new Vector3(0f, 1.22f, 0f), hips);
        head = AddBone("Head", new Vector3(0f, 1.78f, 0.015f), spine);
        leftArm = AddBone("LeftUpperArm", new Vector3(-0.28f, 1.40f, 0f), spine);
        rightArm = AddBone("RightUpperArm", new Vector3(0.28f, 1.40f, 0f), spine);
        leftForearm = AddBone("LeftForearm", new Vector3(-0.36f, 1.10f, 0.08f), leftArm);
        rightForearm = AddBone("RightForearm", new Vector3(0.36f, 1.10f, 0.08f), rightArm);
        leftThigh = AddBone("LeftThigh", new Vector3(-0.13f, 0.62f, 0f), hips);
        rightThigh = AddBone("RightThigh", new Vector3(0.13f, 0.62f, 0f), hips);
        leftShin = AddBone("LeftShin", new Vector3(-0.15f, 0.28f, 0.03f), leftThigh);
        rightShin = AddBone("RightShin", new Vector3(0.15f, 0.28f, 0.03f), rightThigh);
    }

    private void BuildBodyMesh()
    {
        AddPart(PrimitiveType.Capsule, "TorsoSkin", new Vector3(0f, 1.22f, 0f),
            new Vector3(0.48f, 0.49f, 0.28f), Quaternion.identity, 0, spine);
        AddPart(PrimitiveType.Sphere, "HeadSkin", new Vector3(0f, 1.79f, 0.015f),
            new Vector3(0.25f, 0.29f, 0.24f), Quaternion.identity, 1, head);
        AddPart(PrimitiveType.Sphere, "Helmet", new Vector3(0f, 1.94f, 0.015f),
            new Vector3(0.29f, 0.18f, 0.27f), Quaternion.identity, 3, head);
        AddPart(PrimitiveType.Cube, "HelmetPeak", new Vector3(0f, 1.82f, 0.23f),
            new Vector3(0.36f, 0.045f, 0.20f), Quaternion.identity, 3, head);

        AddCapsule("LeftUpperArmMesh", new Vector3(-0.25f, 1.42f, 0f), new Vector3(-0.39f, 1.12f, 0.08f), 0.13f, 0, leftArm);
        AddCapsule("RightUpperArmMesh", new Vector3(0.25f, 1.42f, 0f), new Vector3(0.39f, 1.13f, 0.08f), 0.13f, 0, rightArm);
        AddCapsule("LeftForearmMesh", new Vector3(-0.39f, 1.12f, 0.08f), new Vector3(-0.32f, 0.91f, 0.19f), 0.105f, 1, leftForearm);
        AddCapsule("RightForearmMesh", new Vector3(0.39f, 1.13f, 0.08f), new Vector3(0.31f, 0.91f, 0.19f), 0.105f, 1, rightForearm);

        AddCapsule("LeftThighMesh", new Vector3(-0.13f, 0.82f, 0f), new Vector3(-0.15f, 0.43f, 0.015f), 0.19f, 2, leftThigh);
        AddCapsule("RightThighMesh", new Vector3(0.13f, 0.82f, 0f), new Vector3(0.15f, 0.43f, 0.015f), 0.19f, 2, rightThigh);
        AddCapsule("LeftShinMesh", new Vector3(-0.15f, 0.43f, 0.015f), new Vector3(-0.16f, 0.13f, 0.07f), 0.13f, 2, leftShin);
        AddCapsule("RightShinMesh", new Vector3(0.15f, 0.43f, 0.015f), new Vector3(0.16f, 0.13f, 0.07f), 0.13f, 2, rightShin);
        AddPart(PrimitiveType.Cube, "ChestTrim", new Vector3(0f, 1.28f, 0.268f),
            new Vector3(0.055f, 0.48f, 0.018f), Quaternion.identity, 0, spine);
        AddPart(PrimitiveType.Cube, "LeftShoeMesh", new Vector3(-0.16f, 0.075f, 0.15f),
            new Vector3(0.22f, 0.13f, 0.38f), Quaternion.identity, 3, leftShin);
        AddPart(PrimitiveType.Cube, "RightShoeMesh", new Vector3(0.16f, 0.075f, 0.15f),
            new Vector3(0.22f, 0.13f, 0.38f), Quaternion.identity, 3, rightShin);
        AddPart(PrimitiveType.Sphere, "LeftGlove", new Vector3(-0.32f, 0.89f, 0.2f),
            new Vector3(0.14f, 0.12f, 0.13f), Quaternion.identity, 2, leftForearm);
        AddPart(PrimitiveType.Sphere, "RightGlove", new Vector3(0.31f, 0.89f, 0.2f),
            new Vector3(0.14f, 0.12f, 0.13f), Quaternion.identity, 2, rightForearm);

        Mesh mesh = new Mesh { name = "CricketSkinnedCharacterMesh" };
        mesh.indexFormat = vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.boneWeights = weights.ToArray();
        mesh.subMeshCount = triangles.Length;
        for (int i = 0; i < triangles.Length; i++) mesh.SetTriangles(triangles[i], i, true);
        mesh.RecalculateBounds();

        Matrix4x4[] bindPoses = new Matrix4x4[bones.Count];
        for (int i = 0; i < bones.Count; i++)
            bindPoses[i] = bones[i].worldToLocalMatrix * transform.localToWorldMatrix;
        mesh.bindposes = bindPoses;

        SkinnedMeshRenderer skin = gameObject.AddComponent<SkinnedMeshRenderer>();
        skin.sharedMesh = mesh;
        skin.sharedMaterials = materials;
        skin.bones = bones.ToArray();
        skin.rootBone = hips;
        skin.updateWhenOffscreen = false;
        skin.quality = SkinQuality.Bone4;
        skin.localBounds = new Bounds(new Vector3(0f, 1f, 0f), new Vector3(1.5f, 2.4f, 1.0f));
    }

    private void AddCapsule(string partName, Vector3 start, Vector3 end, float width, int material, Transform bone)
    {
        Vector3 delta = end - start;
        AddPart(PrimitiveType.Capsule, partName, (start + end) * 0.5f,
            new Vector3(width, delta.magnitude * 0.5f + width * 0.35f, width),
            Quaternion.FromToRotation(Vector3.up, delta.normalized), material, bone);
    }

    private void AddPart(PrimitiveType shape, string partName, Vector3 position, Vector3 scale,
        Quaternion rotation, int materialIndex, Transform bone)
    {
        GameObject primitive = GameObject.CreatePrimitive(shape);
        primitive.name = partName + "_Build";
        primitive.transform.SetParent(transform, false);
        primitive.transform.localPosition = position;
        primitive.transform.localRotation = rotation;
        primitive.transform.localScale = scale;
        Collider temporaryCollider = primitive.GetComponent<Collider>();
        if (temporaryCollider != null) temporaryCollider.enabled = false;
        Renderer temporaryRenderer = primitive.GetComponent<Renderer>();
        if (temporaryRenderer != null) temporaryRenderer.enabled = false;
        Mesh source = primitive.GetComponent<MeshFilter>().sharedMesh;
        int boneIndex = bones.IndexOf(bone);
        int firstVertex = vertices.Count;
        Matrix4x4 toRoot = transform.worldToLocalMatrix * primitive.transform.localToWorldMatrix;
        Matrix4x4 normalMatrix = toRoot.inverse.transpose;
        Vector3[] sourceVertices = source.vertices;
        Vector3[] sourceNormals = source.normals;
        Vector2[] sourceUvs = source.uv;
        for (int i = 0; i < sourceVertices.Length; i++)
        {
            vertices.Add(toRoot.MultiplyPoint3x4(sourceVertices[i]));
            normals.Add(normalMatrix.MultiplyVector(sourceNormals[i]).normalized);
            uvs.Add(sourceUvs[i]);
            weights.Add(new BoneWeight { boneIndex0 = boneIndex, weight0 = 1f });
        }
        int[] sourceTriangles = source.triangles;
        List<int> target = triangles[materialIndex];
        for (int i = 0; i < sourceTriangles.Length; i++) target.Add(firstVertex + sourceTriangles[i]);
        Destroy(primitive);
    }
}
