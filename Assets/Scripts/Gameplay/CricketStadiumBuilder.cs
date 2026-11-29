using UnityEngine;

/// <summary>
/// Procedural builder for a basic cricket stadium using Unity meshes/materials.
/// Generates ground, pitch, creases, boundary rope, stands, floodlights and scoreboard.
/// Attach to an empty GameObject and call Build() (or enable buildOnAwake).
/// </summary>
public class CricketStadiumBuilder : MonoBehaviour
{
    [SerializeField] private bool buildOnAwake = true;
    [SerializeField] private float groundRadius = 80f;
    [SerializeField] private float pitchLength = 22f;
    [SerializeField] private float pitchWidth = 3f;

    [Header("Materials")]
    [SerializeField] private Material grassMaterial;
    [SerializeField] private Material pitchMaterial;
    [SerializeField] private Material lineMaterial;
    [SerializeField] private Material standMaterial;
    [SerializeField] private Material floodlightMaterial;

    private void Awake()
    {
        if (buildOnAwake) Build();
    }

    public void Build()
    {
        BuildGround();
        BuildPitch();
        BuildCreases();
        BuildBoundaryRope();
        BuildStands();
        BuildFloodlights();
        BuildScoreboard();
    }

    private void BuildGround()
    {
        var go = CreatePrimitive("Ground", PrimitiveType.Cylinder, new Vector3(0f, -0.05f, 0f), new Vector3(groundRadius * 2f, 0.1f, groundRadius * 2f));
        var r = go.GetComponent<MeshRenderer>();
        if (grassMaterial != null) r.material = grassMaterial;
    }

    private void BuildPitch()
    {
        var go = CreatePrimitive("Pitch", PrimitiveType.Cube, new Vector3(0f, 0.01f, 0f), new Vector3(pitchWidth, 0.02f, pitchLength));
        var r = go.GetComponent<MeshRenderer>();
        if (pitchMaterial != null) r.material = pitchMaterial;
    }

    private void BuildCreases()
    {
        float z = pitchLength * 0.5f - 1.22f; // popping crease offset
        CreatePrimitive("Crease_Batting", PrimitiveType.Cube, new Vector3(0f, 0.02f, z), new Vector3(pitchWidth + 1f, 0.01f, 0.05f));
        CreatePrimitive("Crease_Bowling", PrimitiveType.Cube, new Vector3(0f, 0.02f, -z), new Vector3(pitchWidth + 1f, 0.01f, 0.05f));
    }

    private void BuildBoundaryRope()
    {
        int segments = 64;
        float r = groundRadius - 2f;
        var go = new GameObject("BoundaryRope");
        go.transform.SetParent(transform);
        var lr = go.AddComponent<LineRenderer>();
        lr.positionCount = segments + 1;
        lr.startWidth = 0.12f;
        lr.endWidth = 0.12f;
        if (lineMaterial != null) lr.material = lineMaterial;
        for (int i = 0; i <= segments; i++)
        {
            float a = (i / (float)segments) * Mathf.PI * 2f;
            lr.SetPosition(i, new Vector3(Mathf.Cos(a) * r, 0.1f, Mathf.Sin(a) * r));
        }
    }

    private void BuildStands()
    {
        int count = 8;
        for (int i = 0; i < count; i++)
        {
            float a = (i / (float)count) * Mathf.PI * 2f;
            float r = groundRadius + 6f;
            var pos = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            var go = CreatePrimitive("Stand_" + i, PrimitiveType.Cube, pos, new Vector3(12f, 8f, 6f));
            go.transform.LookAt(new Vector3(0f, 0f, 0f));
            var rr = go.GetComponent<MeshRenderer>();
            if (standMaterial != null) rr.material = standMaterial;
        }
    }

    private void BuildFloodlights()
    {
        int count = 4;
        for (int i = 0; i < count; i++)
        {
            float a = (i / (float)count) * Mathf.PI * 2f + Mathf.PI / 4f;
            float r = groundRadius + 2f;
            var basePos = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            var pole = CreatePrimitive("FloodlightPole_" + i, PrimitiveType.Cylinder, basePos + new Vector3(0f, 12f, 0f), new Vector3(0.6f, 12f, 0.6f));
            var lightGo = new GameObject("FloodlightLight_" + i);
            lightGo.transform.SetParent(transform);
            lightGo.transform.position = basePos + new Vector3(0f, 24f, 0f);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Spot;
            light.range = 90f;
            light.spotAngle = 70f;
            light.intensity = 2f;
            light.color = new Color(1f, 0.95f, 0.85f);
        }
    }

    private void BuildScoreboard()
    {
        var go = CreatePrimitive("Scoreboard", PrimitiveType.Cube, new Vector3(0f, 6f, groundRadius + 8f), new Vector3(18f, 8f, 1f));
        var rr = go.GetComponent<MeshRenderer>();
        if (standMaterial != null) rr.material = standMaterial;
    }

    private GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 position, Vector3 scale)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(transform);
        go.transform.position = position;
        go.transform.localScale = scale;
        return go;
    }
}
