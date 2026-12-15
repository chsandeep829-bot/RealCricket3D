#if UNITY_EDITOR
using System.IO;

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class PrototypeSceneBuilder
{
    private const string SceneFolder = "Assets/Scenes";
    private const string PrefabFolder = "Assets/Prefabs";
    private const string BallPrefabPath = PrefabFolder + "/CricketBall.prefab";
    private const string ScenePath = SceneFolder + "/CricketPrototype.unity";

    [MenuItem("RealCricket3D/Build Match Stadium Scene")]
    public static void BuildPrototypeScene()
    {
        BuildPrototypeSceneInternal(true);
    }

    public static void BuildPrototypeSceneForBuild()
    {
        BuildPrototypeSceneInternal(false);
    }

    private static void BuildPrototypeSceneInternal(bool showDialog)
    {
        EnsureFolder(SceneFolder);
        EnsureFolder(PrefabFolder);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateGround();
        CreatePitch();
        CreateStadium();
        CreateVenueDetails();
        CreatePitchMarkings();
        CreateStumps(new Vector3(0f, 0f, -5.2f), "StrikerStumps");
        CreateStumps(new Vector3(0f, 0f, 6.5f), "BowlerStumps");

        GameObject batter = CreatePlayer("Batter", new Vector3(0f, 0f, -3.8f), Color.blue);
        GameObject bowler = CreatePlayer("Bowler", new Vector3(0f, 0f, 7.8f), Color.red);
        bowler.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        CricketProceduralPlayerAnimation bowlerAnimation = bowler.GetComponent<CricketProceduralPlayerAnimation>();
        GameObject nonStriker = CreatePlayer("NonStriker", new Vector3(0f, 0f, 4.8f), new Color(0.15f, 0.35f, 0.85f));

        Rigidbody batterBody = batter.AddComponent<Rigidbody>();
        batterBody.isKinematic = true;
        batterBody.useGravity = false;
        Transform bat = CreateBat(batter.transform);
        CricketProceduralPlayerAnimation batterAnimation = batter.GetComponent<CricketProceduralPlayerAnimation>();
        if (batterAnimation != null) batterAnimation.SetBat(bat);
        Transform shotDirection = new GameObject("ShotDirection").transform;
        shotDirection.SetParent(batter.transform);
        shotDirection.localPosition = Vector3.zero;
        shotDirection.localRotation = Quaternion.identity;

        GameObject release = new GameObject("BallReleasePoint");
        release.transform.position = new Vector3(0f, 1.2f, 6.2f);
        release.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        CricketBall ballPrefab = CreateBallPrefab();
        GameObject matchObject = new GameObject("MatchManager");
        MatchManager match = matchObject.AddComponent<MatchManager>();
        SetBoolValue(match, "startMatchOnPlay", false);

        // Keep the offline match setup, career profile and tournament save systems
        // in the generated scene so they can be wired to menus without manual creation.
        CricketCareerSaveSystem careerSave = matchObject.AddComponent<CricketCareerSaveSystem>();
        CricketTournamentManager tournament = matchObject.AddComponent<CricketTournamentManager>();
        CricketMatchSetupController matchSetup = matchObject.AddComponent<CricketMatchSetupController>();
        SetObjectReference(matchSetup, "matchManager", match);
        SetObjectReference(matchSetup, "tournamentManager", tournament);
        CricketMatchProgressionBridge progression =
            matchObject.AddComponent<CricketMatchProgressionBridge>();
        SetObjectReference(progression, "matchManager", match);
        SetObjectReference(progression, "careerSave", careerSave);
        SetObjectReference(progression, "tournament", tournament);
        SetObjectReference(matchSetup, "progressionBridge", progression);
        CricketPostMatchMenuController postMatch =
            matchObject.AddComponent<CricketPostMatchMenuController>();
        SetObjectReference(postMatch, "matchManager", match);
        SetObjectReference(postMatch, "careerSave", careerSave);
        SetObjectReference(postMatch, "tournament", tournament);

        GameObject bowlingObject = new GameObject("BowlingController");
        BowlingController bowling = bowlingObject.AddComponent<BowlingController>();
        SetObjectReference(bowling, "ballPrefab", ballPrefab);
        SetObjectReference(bowling, "releasePoint", release.transform);
        SetObjectReference(bowling, "playerAnimation", bowlerAnimation);

        BowlingVariationController variations = bowlingObject.AddComponent<BowlingVariationController>();
        SetObjectReference(variations, "ballPrefab", ballPrefab);
        SetObjectReference(variations, "releasePoint", release.transform);
        SetObjectReference(variations, "playerAnimation", bowlerAnimation);
        ConfigureBowlingProfiles(variations);

        BattingController batting = batter.AddComponent<BattingController>();
        SetObjectReference(batting, "bat", bat);
        SetObjectReference(batting, "shotDirection", shotDirection);

        ShotSelectionController shots = batter.AddComponent<ShotSelectionController>();
        SetObjectReference(shots, "battingController", batting);
        SetObjectReference(shots, "shotDirection", shotDirection);

        MatchScoringRules scoring = matchObject.AddComponent<MatchScoringRules>();
        SetObjectReference(scoring, "matchManager", match);
        CricketBallDeliveryResolver deliveryResolver =
            matchObject.AddComponent<CricketBallDeliveryResolver>();
        SetObjectReference(deliveryResolver, "matchManager", match);
        matchObject.AddComponent<CricketGraphicsSettings>();
        matchObject.AddComponent<CricketMatchAudioDirector>();

        CreateBoundary(match);
        CreateWicketTrigger(match);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();
        cameraObject.transform.position = new Vector3(0f, 5f, -11f);
        cameraObject.transform.rotation = Quaternion.Euler(18f, 0f, 0f);
        CricketCameraFollow follow = cameraObject.AddComponent<CricketCameraFollow>();
        SetObjectReference(follow, "target", batter.transform);
        CricketMatchCameraDirector cameraDirector = cameraObject.AddComponent<CricketMatchCameraDirector>();
        SetObjectReference(cameraDirector, "cameraFollow", follow);
        SetObjectReference(cameraDirector, "batterTarget", batter.transform);
        SetObjectReference(matchSetup, "cameraDirector", cameraDirector);

        CreateLighting();
        RunningBetweenWicketsController running = matchObject.AddComponent<RunningBetweenWicketsController>();
        SetObjectReference(running, "strikerBatter", batter.transform);
        SetObjectReference(running, "nonStrikerBatter", nonStriker.transform);
        SetObjectReference(running, "strikerCrease", CreateCreaseMarker("StrikerCrease", new Vector3(0f, 1f, -4.5f)));
        SetObjectReference(running, "nonStrikerCrease", CreateCreaseMarker("NonStrikerCrease", new Vector3(0f, 1f, 5.5f)));
        SetObjectReference(running, "matchManager", match);
        CreateRunOutZone(new Vector3(0f, 0.8f, 6.5f), match, running);
        CreateStumpingZone(new Vector3(0f, 0.8f, -6.3f), match, running);
        CreateFielderThrowSetup(match, running);
        CreateCatchFielder("LeftSlipFielder", new Vector3(-4f, 0f, -1f), match);
        CreateCatchFielder("RightSlipFielder", new Vector3(4f, 0f, -1f), match);
        CreateCatchFielder("Wicketkeeper", new Vector3(0f, 0f, -8.2f), match);
        CreateCatchFielder("DeepFineLeg", new Vector3(-13f, 0f, -12f), match);
        CreateCatchFielder("DeepSquareLeg", new Vector3(13f, 0f, -12f), match);
        CreateCatchFielder("MidOff", new Vector3(-16f, 0f, 0f), match);
        CreateCatchFielder("MidOn", new Vector3(16f, 0f, 0f), match);
        CreateCatchFielder("LongOff", new Vector3(-11f, 0f, 13f), match);
        CreateCatchFielder("LongOn", new Vector3(11f, 0f, 13f), match);

        GameObject fieldingManager = new GameObject("FieldingTeamManager");
        fieldingManager.AddComponent<FielderTeamController>();

        CricketMatchPauseController pauseController =
            matchObject.AddComponent<CricketMatchPauseController>();

        CreateControls(bowling, variations, batting, shots, running, match,
            pauseController, matchSetup, postMatch);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        if (showDialog)
        {
            EditorUtility.DisplayDialog(
                "RealCricket3D",
                "3D cricket match stadium scene created at " + ScenePath +
                "\nThe generated venue includes covered stands, crowd seating, boundary LED panels, pitch markings, pavilion and broadcast scoreboard. Replace procedural character art with rigged production assets before commercial release.",
                "OK");
        }
    }

    private static void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Outfield";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(3f, 1f, 5f);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial("OutfieldMaterial", new Color(0.12f, 0.36f, 0.16f));
    }

    private static void CreatePitch()
    {
        GameObject pitch = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pitch.name = "Pitch";
        pitch.transform.position = new Vector3(0f, 0.025f, 0.5f);
        pitch.transform.localScale = new Vector3(2.8f, 0.05f, 12f);
        pitch.GetComponent<Renderer>().sharedMaterial = MakeMaterial("PitchMaterial", new Color(0.62f, 0.48f, 0.31f));
    }

    private static void CreateStadium()
    {
        Material standMaterial = MakeMaterial("StadiumStandMaterial", new Color(0.025f, 0.055f, 0.12f));
        Material seatMaterial = MakeMaterial("StadiumSeatMaterial", new Color(0.08f, 0.22f, 0.38f));
        Material crowdA = MakeMaterial("CrowdBlueMaterial", new Color(0.12f, 0.32f, 0.72f));
        Material crowdB = MakeMaterial("CrowdWhiteMaterial", new Color(0.82f, 0.86f, 0.92f));
        Material crowdC = MakeMaterial("CrowdGoldMaterial", new Color(0.95f, 0.62f, 0.12f));
        Material crowdSkin = MakeMaterial("CrowdSkinMaterial", new Color(0.62f, 0.42f, 0.29f));

        // Four compact grandstand banks frame the playable oval without blocking the camera.
        CreateStandBank("NorthStand", new Vector3(0f, 3.2f, 25f),
            new Vector3(46f, 6.4f, 5f), standMaterial, seatMaterial);
        CreateStandBank("SouthStand", new Vector3(0f, 3.2f, -25f),
            new Vector3(46f, 6.4f, 5f), standMaterial, seatMaterial);
        CreateStandBank("EastStand", new Vector3(25f, 3.2f, 0f),
            new Vector3(5f, 6.4f, 42f), standMaterial, seatMaterial);
        CreateStandBank("WestStand", new Vector3(-25f, 3.2f, 0f),
            new Vector3(5f, 6.4f, 42f), standMaterial, seatMaterial);

        // Lightweight crowd blocks add stadium scale while keeping the prototype mobile-friendly.
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 14; i++)
            {
                float x = -20f + i * 3f;
                Material crowdMaterial = (i % 3 == 0) ? crowdA :
                    (i % 3 == 1 ? crowdB : crowdC);
                CreateCrowdCluster("NorthCrowd_" + row + "_" + i,
                    new Vector3(x, 6.2f + row * 0.45f, 22.2f + row * 0.55f), crowdMaterial, crowdSkin);
                CreateCrowdCluster("SouthCrowd_" + row + "_" + i,
                    new Vector3(x, 6.2f + row * 0.45f, -22.2f - row * 0.55f), crowdMaterial, crowdSkin);
            }
        }

        CreateFloodlight("Floodlight_NW", new Vector3(-23f, 0f, 20f));
        CreateFloodlight("Floodlight_NE", new Vector3(23f, 0f, 20f));
        CreateFloodlight("Floodlight_SW", new Vector3(-23f, 0f, -20f));
        CreateFloodlight("Floodlight_SE", new Vector3(23f, 0f, -20f));

        // Boundary markers make the playable oval readable from the broadcast camera.
        for (int i = 0; i < 32; i++)
        {
            float angle = i * Mathf.PI * 2f / 32f;
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = "BoundaryMarker_" + i;
            marker.transform.position = new Vector3(Mathf.Cos(angle) * 19f, 0.12f,
                Mathf.Sin(angle) * 19f);
            marker.transform.localScale = Vector3.one * 0.22f;
            marker.GetComponent<Renderer>().sharedMaterial =
                (i % 2 == 0) ? crowdB : crowdC;
        }
    }

    // Adds a complete match-venue layer: roof trusses, concourse, LED perimeter,
    // sight screens, broadcast scoreboard, boundary rope and field markings.
    private static void CreateVenueDetails()
    {
        Material concrete = MakeMaterial("VenueConcrete", new Color(0.16f, 0.19f, 0.23f));
        Material roof = MakeMaterial("VenueRoof", new Color(0.035f, 0.055f, 0.075f));
        Material led = MakeMaterial("LEDPerimeter", new Color(0.02f, 0.32f, 0.30f));
        Material rope = MakeMaterial("BoundaryRope", new Color(0.96f, 0.88f, 0.62f));
        Material screen = MakeMaterial("SightScreen", new Color(0.92f, 0.93f, 0.88f));
        Material glass = MakeMaterial("PavilionGlass", new Color(0.10f, 0.28f, 0.38f));

        // Continuous concourse and roof fascia make the four stands read as one venue.
        CreateVenueBox("NorthConcourse", new Vector3(0f, 1.0f, 20.5f), new Vector3(48f, 1.1f, 2.2f), concrete);
        CreateVenueBox("SouthConcourse", new Vector3(0f, 1.0f, -20.5f), new Vector3(48f, 1.1f, 2.2f), concrete);
        CreateVenueBox("EastConcourse", new Vector3(20.5f, 1.0f, 0f), new Vector3(2.2f, 1.1f, 42f), concrete);
        CreateVenueBox("WestConcourse", new Vector3(-20.5f, 1.0f, 0f), new Vector3(2.2f, 1.1f, 42f), concrete);
        CreateVenueBox("NorthRoofCanopy", new Vector3(0f, 8.1f, 24.7f), new Vector3(49f, 0.42f, 7.2f), roof);
        CreateVenueBox("SouthRoofCanopy", new Vector3(0f, 8.1f, -24.7f), new Vector3(49f, 0.42f, 7.2f), roof);
        CreateVenueBox("EastRoofCanopy", new Vector3(24.7f, 8.1f, 0f), new Vector3(7.2f, 0.42f, 43f), roof);
        CreateVenueBox("WestRoofCanopy", new Vector3(-24.7f, 8.1f, 0f), new Vector3(7.2f, 0.42f, 43f), roof);

        // Steel roof supports and vomitory portals.
        for (int i = 0; i < 9; i++)
        {
            float x = -21f + i * 5.25f;
            CreateVenueBox("NorthRoofSupport_" + i, new Vector3(x, 6.2f, 22.1f), new Vector3(0.22f, 4.1f, 0.22f), concrete);
            CreateVenueBox("SouthRoofSupport_" + i, new Vector3(x, 6.2f, -22.1f), new Vector3(0.22f, 4.1f, 0.22f), concrete);
        }

        // LED advertising ring and boundary rope follow an oval instead of a single box trigger.
        for (int i = 0; i < 80; i++)
        {
            float angle = i * Mathf.PI * 2f / 80f;
            Vector3 p = new Vector3(Mathf.Cos(angle) * 19.2f, 0.34f, Mathf.Sin(angle) * 19.2f);
            GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "BoundaryLED_" + i;
            panel.transform.position = p;
            panel.transform.rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
            panel.transform.localScale = new Vector3(1.52f, 0.48f, 0.16f);
            panel.GetComponent<Renderer>().sharedMaterial = led;
            Object.DestroyImmediate(panel.GetComponent<Collider>());
            GameObject ropeSegment = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ropeSegment.name = "BoundaryRope_" + i;
            ropeSegment.transform.position = new Vector3(p.x, 0.13f, p.z);
            ropeSegment.transform.localScale = Vector3.one * 0.13f;
            ropeSegment.GetComponent<Renderer>().sharedMaterial = rope;
            Object.DestroyImmediate(ropeSegment.GetComponent<Collider>());
        }

        CreateVenueBox("NorthSightScreen", new Vector3(0f, 3.2f, 17.2f), new Vector3(12f, 5.8f, 0.55f), screen);
        CreateVenueBox("SouthSightScreen", new Vector3(0f, 3.2f, -17.2f), new Vector3(12f, 5.8f, 0.55f), screen);
        CreateVenueBox("BroadcastScoreboard", new Vector3(0f, 7.3f, 28.1f), new Vector3(13f, 4.4f, 0.65f), roof);
        CreateVenueBox("ScoreboardScreen", new Vector3(0f, 7.35f, 27.72f), new Vector3(11.8f, 3.1f, 0.08f), led);
        GameObject scoreTextObject = new GameObject("VenueScoreboardText");
        scoreTextObject.transform.position = new Vector3(0f, 7.35f, 27.62f);
        scoreTextObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        TextMesh scoreText = scoreTextObject.AddComponent<TextMesh>();
        scoreText.text = "REAL CRICKET 3D  |  HOME  000/0  -  AWAY  000/0";
        scoreText.fontSize = 72;
        scoreText.characterSize = 0.075f;
        scoreText.anchor = TextAnchor.MiddleCenter;
        scoreText.alignment = TextAlignment.Center;
        scoreText.color = Color.white;
        CricketVenueScoreboard liveScoreboard = scoreTextObject.AddComponent<CricketVenueScoreboard>();
        SetObjectReference(liveScoreboard, "matchManager", Object.FindObjectOfType<MatchManager>());

        // Glass-fronted pavilion and team dugouts add recognizable cricket-ground landmarks.
        CreateVenueBox("PavilionBase", new Vector3(0f, 2.1f, 30.8f), new Vector3(18f, 4.2f, 3.5f), concrete);
        CreateVenueBox("PavilionGlassFront", new Vector3(0f, 2.3f, 28.98f), new Vector3(15.5f, 2.8f, 0.08f), glass);
        CreateVenueBox("HomeDugout", new Vector3(-13.5f, 0.8f, -13.2f), new Vector3(6.2f, 1.6f, 2.2f), concrete);
        CreateVenueBox("AwayDugout", new Vector3(13.5f, 0.8f, -13.2f), new Vector3(6.2f, 1.6f, 2.2f), concrete);
    }

    private static void CreatePitchMarkings()
    {
        Material white = MakeMaterial("PitchLineMaterial", new Color(0.96f, 0.95f, 0.86f));
        Material grass = MakeMaterial("MowingStripeMaterial", new Color(0.16f, 0.42f, 0.19f));
        // Alternating cut bands create visible outfield mowing patterns at broadcast distance.
        for (int i = 0; i < 10; i++)
        {
            float z = -18f + i * 4f;
            CreateVenueBox("MowingStripe_" + i, new Vector3(0f, 0.012f, z), new Vector3(37.5f, 0.012f, 1.95f), grass);
        }
        // Crease lines, return creases and pitch centre marks.
        CreateVenueBox("StrikerPoppingCrease", new Vector3(0f, 0.061f, -4.15f), new Vector3(2.65f, 0.018f, 0.055f), white);
        CreateVenueBox("BowlerPoppingCrease", new Vector3(0f, 0.061f, 5.15f), new Vector3(2.65f, 0.018f, 0.055f), white);
        CreateVenueBox("StrikerReturnLeft", new Vector3(-1.22f, 0.061f, -3.72f), new Vector3(0.055f, 0.018f, 0.9f), white);
        CreateVenueBox("StrikerReturnRight", new Vector3(1.22f, 0.061f, -3.72f), new Vector3(0.055f, 0.018f, 0.9f), white);
        CreateVenueBox("BowlerReturnLeft", new Vector3(-1.22f, 0.061f, 4.72f), new Vector3(0.055f, 0.018f, 0.9f), white);
        CreateVenueBox("BowlerReturnRight", new Vector3(1.22f, 0.061f, 4.72f), new Vector3(0.055f, 0.018f, 0.9f), white);
        CreateVenueBox("PitchCentreMark", new Vector3(0f, 0.061f, 0.5f), new Vector3(0.08f, 0.018f, 0.22f), white);
    }

    private static GameObject CreateVenueBox(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
        item.name = name;
        item.transform.position = position;
        item.transform.localScale = scale;
        item.GetComponent<Renderer>().sharedMaterial = material;
        return item;
    }

    private static void CreateStandBank(string name, Vector3 position, Vector3 scale,
        Material bodyMaterial, Material seatMaterial)
    {
        GameObject stand = GameObject.CreatePrimitive(PrimitiveType.Cube);
        stand.name = name;
        stand.transform.position = position;
        stand.transform.localScale = scale;
        stand.GetComponent<Renderer>().sharedMaterial = bodyMaterial;

        for (int tier = 0; tier < 3; tier++)
        {
            GameObject fascia = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fascia.name = name + "_Tier_" + tier;
            fascia.transform.position = position + Vector3.up * (-1.7f + tier * 1.7f);
            fascia.transform.localScale = new Vector3(scale.x * 1.015f, 0.16f, scale.z * 1.04f);
            fascia.GetComponent<Renderer>().sharedMaterial = seatMaterial;
        }
    }

    private static void CreateCrowdCluster(string name, Vector3 position, Material material, Material skinMaterial)
    {
        GameObject crowd = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        crowd.name = name;
        crowd.transform.position = position;
        crowd.transform.localScale = new Vector3(0.24f, 0.28f, 0.18f);
        crowd.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(crowd.GetComponent<Collider>());

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = name + "_Head";
        head.transform.position = position + new Vector3(0f, 0.24f, 0f);
        head.transform.localScale = new Vector3(0.17f, 0.17f, 0.17f);
        head.GetComponent<Renderer>().sharedMaterial = skinMaterial;
        Object.DestroyImmediate(head.GetComponent<Collider>());
    }

    private static void CreateFloodlight(string name, Vector3 position)
    {
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = name + "_Pole";
        pole.transform.position = position + Vector3.up * 8f;
        pole.transform.localScale = new Vector3(0.18f, 8f, 0.18f);
        pole.GetComponent<Renderer>().sharedMaterial =
            MakeMaterial(name + "_PoleMaterial", new Color(0.18f, 0.2f, 0.24f));

        GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lamp.name = name + "_LampPanel";
        lamp.transform.position = position + new Vector3(0f, 16f, 0f);
        lamp.transform.localScale = new Vector3(2.4f, 0.9f, 0.35f);
        lamp.GetComponent<Renderer>().sharedMaterial =
            MakeMaterial(name + "_LampMaterial", new Color(0.88f, 0.94f, 1f));

        Light floodlight = lamp.AddComponent<Light>();
        floodlight.type = LightType.Point;
        floodlight.range = 26f;
        floodlight.intensity = 1.6f;
        floodlight.shadows = LightShadows.None;
        floodlight.color = new Color(0.78f, 0.86f, 1f);
    }

    // Builds an original articulated low-poly cricketer from separate 3D mesh parts.
    // This is a lightweight asset-free fallback; production scanned/rigged character art
    // and authored animation clips can replace this model without changing gameplay scripts.
    private static GameObject CreatePlayer(string name, Vector3 position, Color color)
    {
        string importedPrefabPath = "Assets/Art/Characters/Prefabs/" + name + ".prefab";
        GameObject importedPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(importedPrefabPath);
        if (importedPrefab != null)
        {
            GameObject importedPlayer = PrefabUtility.InstantiatePrefab(importedPrefab) as GameObject;
            if (importedPlayer != null)
            {
                importedPlayer.name = name;
                importedPlayer.transform.position = position;
                if (importedPlayer.GetComponent<CapsuleCollider>() == null)
                {
                    CapsuleCollider importedCollider = importedPlayer.AddComponent<CapsuleCollider>();
                    importedCollider.center = new Vector3(0f, 0.92f, 0f);
                    importedCollider.height = 1.84f;
                    importedCollider.radius = 0.31f;
                }
                if (importedPlayer.GetComponent<CricketHumanoidAnimationBridge>() == null &&
                    importedPlayer.GetComponentInChildren<Animator>() != null)
                    importedPlayer.AddComponent<CricketHumanoidAnimationBridge>();
                if (importedPlayer.GetComponent<CricketProceduralPlayerAnimation>() == null)
                    importedPlayer.AddComponent<CricketProceduralPlayerAnimation>();
                return importedPlayer;
            }
        }

        GameObject player = new GameObject(name);
        player.transform.position = position;
        player.AddComponent<CapsuleCollider>();
        CapsuleCollider bodyCollider = player.GetComponent<CapsuleCollider>();
        bodyCollider.center = new Vector3(0f, 0.92f, 0f);
        bodyCollider.height = 1.84f;
        bodyCollider.radius = 0.31f;

        Material kit = MakeMaterial(name + "_Kit", color);
        Material trousers = MakeMaterial(name + "_Trousers", new Color(0.055f, 0.075f, 0.11f));
        Material skin = MakeMaterial(name + "_Skin", new Color(0.62f, 0.39f, 0.25f));
        Material pads = MakeMaterial(name + "_Pads", new Color(0.9f, 0.9f, 0.84f));
        Material helmet = MakeMaterial(name + "_Helmet", new Color(0.08f, 0.12f, 0.19f));
        Material shoes = MakeMaterial(name + "_Shoes", new Color(0.035f, 0.04f, 0.05f));
        Material trim = MakeMaterial(name + "_Trim", new Color(0.92f, 0.68f, 0.16f));

        CreatePlayerPart(player.transform, PrimitiveType.Capsule, "Torso",
            new Vector3(0f, 1.22f, 0f), new Vector3(0.48f, 0.48f, 0.27f), kit);
        CreatePlayerPart(player.transform, PrimitiveType.Sphere, "Head",
            new Vector3(0f, 1.79f, 0.015f), new Vector3(0.25f, 0.29f, 0.24f), skin);
        CreatePlayerPart(player.transform, PrimitiveType.Sphere, "HelmetShell",
            new Vector3(0f, 1.94f, 0.015f), new Vector3(0.29f, 0.18f, 0.27f), helmet);
        CreatePlayerPart(player.transform, PrimitiveType.Cube, "HelmetPeak",
            new Vector3(0f, 1.82f, 0.25f), new Vector3(0.36f, 0.045f, 0.22f), helmet);

        CreateLimb(player.transform, "LeftUpperArm", new Vector3(-0.25f, 1.42f, 0f),
            new Vector3(-0.39f, 1.12f, 0.08f), 0.13f, kit);
        CreateLimb(player.transform, "LeftForearm", new Vector3(-0.39f, 1.12f, 0.08f),
            new Vector3(-0.32f, 0.91f, 0.19f), 0.105f, skin);
        CreateLimb(player.transform, "RightUpperArm", new Vector3(0.25f, 1.42f, 0f),
            new Vector3(0.39f, 1.13f, 0.08f), 0.13f, kit);
        CreateLimb(player.transform, "RightForearm", new Vector3(0.39f, 1.13f, 0.08f),
            new Vector3(0.31f, 0.91f, 0.19f), 0.105f, skin);
        CreatePlayerPart(player.transform, PrimitiveType.Sphere, "LeftGlove",
            new Vector3(-0.32f, 0.89f, 0.2f), new Vector3(0.14f, 0.12f, 0.13f), pads);
        CreatePlayerPart(player.transform, PrimitiveType.Sphere, "RightGlove",
            new Vector3(0.31f, 0.89f, 0.2f), new Vector3(0.14f, 0.12f, 0.13f), pads);

        CreateLimb(player.transform, "LeftThigh", new Vector3(-0.13f, 0.82f, 0f),
            new Vector3(-0.15f, 0.43f, 0.015f), 0.19f, trousers);
        CreateLimb(player.transform, "RightThigh", new Vector3(0.13f, 0.82f, 0f),
            new Vector3(0.15f, 0.43f, 0.015f), 0.19f, trousers);
        CreateLimb(player.transform, "LeftShin", new Vector3(-0.15f, 0.43f, 0.015f),
            new Vector3(-0.16f, 0.13f, 0.07f), 0.13f, pads);
        CreateLimb(player.transform, "RightShin", new Vector3(0.15f, 0.43f, 0.015f),
            new Vector3(0.16f, 0.13f, 0.07f), 0.13f, pads);
        CreatePlayerPart(player.transform, PrimitiveType.Cube, "LeftShoe",
            new Vector3(-0.16f, 0.075f, 0.15f), new Vector3(0.22f, 0.13f, 0.38f), shoes);
        CreatePlayerPart(player.transform, PrimitiveType.Cube, "RightShoe",
            new Vector3(0.16f, 0.075f, 0.15f), new Vector3(0.22f, 0.13f, 0.38f), shoes);
        CreatePlayerPart(player.transform, PrimitiveType.Cube, "ChestStripe",
            new Vector3(0f, 1.28f, 0.268f), new Vector3(0.055f, 0.55f, 0.018f), trim);

        Material helmetGrill = MakeMaterial(name + "_HelmetGrill", new Color(0.68f, 0.73f, 0.78f));
        CreateLimb(player.transform, "HelmetGrillLeft", new Vector3(-0.15f, 1.83f, 0.19f),
            new Vector3(-0.10f, 1.55f, 0.25f), 0.022f, helmetGrill);
        CreateLimb(player.transform, "HelmetGrillRight", new Vector3(0.15f, 1.83f, 0.19f),
            new Vector3(0.10f, 1.55f, 0.25f), 0.022f, helmetGrill);
        CreateLimb(player.transform, "HelmetGrillCrossbar", new Vector3(-0.11f, 1.68f, 0.25f),
            new Vector3(0.11f, 1.68f, 0.25f), 0.018f, helmetGrill);
        CreatePlayerPart(player.transform, PrimitiveType.Cube, "LeftGloveCuff",
            new Vector3(-0.32f, 0.99f, 0.17f), new Vector3(0.16f, 0.08f, 0.12f), trim);
        CreatePlayerPart(player.transform, PrimitiveType.Cube, "RightGloveCuff",
            new Vector3(0.31f, 0.99f, 0.17f), new Vector3(0.16f, 0.08f, 0.12f), trim);

        TextMesh jerseyNumber = new GameObject("JerseyNumber").AddComponent<TextMesh>();
        jerseyNumber.transform.SetParent(player.transform, false);
        jerseyNumber.transform.localPosition = new Vector3(0f, 1.20f, 0.285f);
        jerseyNumber.transform.localRotation = Quaternion.identity;
        jerseyNumber.characterSize = 0.075f;
        jerseyNumber.fontSize = 42;
        jerseyNumber.anchor = TextAnchor.MiddleCenter;
        jerseyNumber.alignment = TextAlignment.Center;
        jerseyNumber.color = new Color(1f, 0.82f, 0.28f);
        jerseyNumber.text = name == "Bowler" ? "07" : "18";

        CricketSkinnedCharacter skinnedCharacter = player.AddComponent<CricketSkinnedCharacter>();
        SerializedObject rigSettings = new SerializedObject(skinnedCharacter);
        rigSettings.FindProperty("kitColor").colorValue = color;
        rigSettings.ApplyModifiedPropertiesWithoutUndo();
        player.AddComponent<CricketProceduralPlayerAnimation>();
        return player;
    }

    private static GameObject CreatePlayerPart(Transform parent, PrimitiveType shape,
        string partName, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return part;
    }

    private static void CreateLimb(Transform parent, string partName, Vector3 start,
        Vector3 end, float width, Material material)
    {
        Vector3 delta = end - start;
        GameObject limb = CreatePlayerPart(parent, PrimitiveType.Capsule, partName,
            (start + end) * 0.5f, new Vector3(width, delta.magnitude * 0.5f + width * 0.35f, width),
            material);
        limb.transform.localRotation = Quaternion.FromToRotation(Vector3.up, delta.normalized);
    }

    private static Transform CreateBat(Transform parent)
    {
        GameObject bat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bat.name = "Bat";
        bat.transform.SetParent(parent);
        bat.transform.localPosition = new Vector3(0.42f, 0.8f, 0.45f);
        bat.transform.localRotation = Quaternion.Euler(0f, 0f, -12f);
        bat.transform.localScale = new Vector3(0.14f, 0.95f, 0.32f);
        bat.GetComponent<Renderer>().sharedMaterial = MakeMaterial("BatMaterial", new Color(0.55f, 0.28f, 0.1f));
        return bat.transform;
    }

    private static void CreateStumps(Vector3 position, string name)
    {
        GameObject root = new GameObject(name);
        root.transform.position = position;
        for (int i = -1; i <= 1; i++)
        {
            GameObject stump = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stump.name = "Stump";
            stump.transform.SetParent(root.transform);
            stump.transform.localPosition = new Vector3(i * 0.18f, 0.55f, 0f);
            stump.transform.localScale = new Vector3(0.035f, 0.55f, 0.035f);
            stump.GetComponent<Renderer>().sharedMaterial = MakeMaterial("StumpMaterial", Color.white);
        }
    }

    private static CricketBall CreateBallPrefab()
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "CricketBall";
        ball.transform.localScale = Vector3.one * 0.14f;
        ball.GetComponent<Renderer>().sharedMaterial = MakeMaterial("BallMaterial", new Color(0.55f, 0.035f, 0.045f));
        Material seam = MakeMaterial("BallSeamMaterial", new Color(0.94f, 0.87f, 0.72f));
        for (int i = 0; i < 2; i++)
        {
            GameObject seamLine = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            seamLine.name = "BallSeam";
            seamLine.transform.SetParent(ball.transform, false);
            seamLine.transform.localPosition = new Vector3(i == 0 ? -0.025f : 0.025f, 0f, 0f);
            seamLine.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            seamLine.transform.localScale = new Vector3(0.004f, 0.071f, 0.004f);
            seamLine.GetComponent<Renderer>().sharedMaterial = seam;
            Object.DestroyImmediate(seamLine.GetComponent<Collider>());
        }

        Rigidbody body = ball.AddComponent<Rigidbody>();
        body.mass = 0.16f;
        body.drag = 0.02f;
        body.angularDrag = 0.05f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.interpolation = RigidbodyInterpolation.Interpolate;

        CricketBall cricketBall = ball.AddComponent<CricketBall>();
        SetObjectReference(cricketBall, "body", body);
        // Give every generated delivery and struck ball bounded drag and spin drift.
        ball.AddComponent<CricketBallAerodynamics>();
        PrefabUtility.SaveAsPrefabAsset(ball, BallPrefabPath);
        Object.DestroyImmediate(ball);
        return AssetDatabase.LoadAssetAtPath<CricketBall>(BallPrefabPath);
    }

    private static void CreateBoundary(MatchManager match)
    {
        // A complete oval boundary: scoring works around the whole ground, not only one end.
        const int segments = 80;
        const float radiusX = 19.2f;
        const float radiusZ = 19.2f;
        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;
            GameObject boundary = new GameObject("BoundaryScoringTrigger_" + i);
            boundary.transform.position = new Vector3(
                Mathf.Cos(angle) * radiusX, 2f, Mathf.Sin(angle) * radiusZ);
            boundary.transform.rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
            BoxCollider trigger = boundary.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(1.65f, 8f, 1.25f);
            BoundaryScoringZone zone = boundary.AddComponent<BoundaryScoringZone>();
            SetObjectReference(zone, "matchManager", match);
        }
    }

    private static void CreateWicketTrigger(MatchManager match)
    {
        GameObject wicket = new GameObject("StrikerWicketTrigger");
        wicket.transform.position = new Vector3(0f, 0.8f, -5.2f);
        BoxCollider trigger = wicket.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(1.1f, 1.6f, 0.35f);
        WicketTrigger wicketTrigger = wicket.AddComponent<WicketTrigger>();
        SetObjectReference(wicketTrigger, "matchManager", match);
    }

    private static void CreateControls(BowlingController bowling, BowlingVariationController variations,
        BattingController batting, ShotSelectionController shots,
        RunningBetweenWicketsController running, MatchManager match,
        CricketMatchPauseController pauseController, CricketMatchSetupController matchSetup,
        CricketPostMatchMenuController postMatch)
    {
        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObject = new GameObject("GameHUD", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CricketSafeArea));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject scoreObject = new GameObject("Score", typeof(RectTransform), typeof(Text));
        scoreObject.transform.SetParent(canvas.transform, false);
        RectTransform scoreRect = scoreObject.GetComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(0.02f, 0.88f);
        scoreRect.anchorMax = new Vector2(0.35f, 0.99f);
        scoreRect.offsetMin = Vector2.zero;
        scoreRect.offsetMax = Vector2.zero;
        Text scoreText = scoreObject.GetComponent<Text>();
        scoreText.fontSize = 34;
        scoreText.color = Color.white;
        scoreText.text = "0/0  0.0";
        SetObjectReference(match, "scoreText", scoreText);

        CreateSwipeArea(canvas.transform, shots);

        CreateButton(canvas.transform, "FAST", new Vector2(0.92f, 0.08f), variations.BowlFast);
        CreateButton(canvas.transform, "SPIN", new Vector2(0.80f, 0.08f), variations.BowlOffSpin);
        CreateButton(canvas.transform, "SHOT", new Vector2(0.68f, 0.08f), shots.PlaySelectedShot);
        CreateButton(canvas.transform, "RUN", new Vector2(0.56f, 0.08f), running.RequestRun);
        CreateButton(canvas.transform, "2 RUN", new Vector2(0.44f, 0.08f), running.RequestTwoRuns);
        CreateButton(canvas.transform, "DRIVE", new Vector2(0.32f, 0.08f), shots.SelectDrive);
        CreateButton(canvas.transform, "PULL", new Vector2(0.20f, 0.08f), shots.SelectPull);
        CreateButton(canvas.transform, "LOFT", new Vector2(0.18f, 0.18f), shots.SelectLofted);
        CreateButton(canvas.transform, "STROKE", new Vector2(0.40f, 0.18f), shots.SelectStroke);
        CreateButton(canvas.transform, "PUSH", new Vector2(0.62f, 0.18f), shots.SelectPush);
        CreateButton(canvas.transform, "LEAVE", new Vector2(0.84f, 0.18f), shots.SelectLeave);
        CreateButton(canvas.transform, "PAUSE / RESUME",
            new Vector2(0.94f, 0.93f), pauseController.TogglePause);
        CreateMatchSetupMenu(canvas.transform, matchSetup);
        CreatePostMatchMenu(canvas.transform, postMatch);
        CreatePauseMenu(canvas.transform, pauseController);

        // Do not leave gameplay controls visible behind the initial setup overlay.
        // The setup action explicitly reveals the HUD after a match is started.
        for (int i = 0; i < canvas.transform.childCount; i++)
        {
            GameObject child = canvas.transform.GetChild(i).gameObject;
            if (child.name != "MatchSetupMenu" && child.name != "PostMatchResultPanel")
                child.SetActive(false);
        }
    }


    private static void CreatePauseMenu(Transform canvas, CricketMatchPauseController pauseController)
    {
        GameObject panel = new GameObject("PauseMenuPanel",
            typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas, false);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image background = panel.GetComponent<Image>();
        background.color = new Color(0.005f, 0.012f, 0.025f, 0.88f);

        CreateMenuText(panel.transform, "MATCH PAUSED",
            new Vector2(0.5f, 0.62f), new Vector2(720f, 110f), 52);
        CreateButton(panel.transform, "RESUME MATCH",
            new Vector2(0.5f, 0.43f), pauseController.Resume);

        SetObjectReference(pauseController, "pausePanel", panel);
        panel.SetActive(false);
    }

    private static void CreateMatchSetupMenu(Transform canvas, CricketMatchSetupController setup)
    {
        GameObject panel = new GameObject("MatchSetupMenu",
            typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.20f, 0.16f);
        panelRect.anchorMax = new Vector2(0.80f, 0.84f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.008f, 0.025f, 0.055f, 0.72f);

        CreateMenuText(panel.transform, "REALCRICKET3D  |  MATCH SETUP",
            new Vector2(0.5f, 0.88f), new Vector2(780f, 70f), 38);

        Text status = CreateMenuText(panel.transform, "INDIA vs AUSTRALIA",
            new Vector2(0.5f, 0.70f), new Vector2(780f, 60f), 30);
        SetObjectReference(setup, "setupStatus", status);

        CreateButton(panel.transform, "CHANGE TEAM A",
            new Vector2(0.27f, 0.58f), setup.SelectNextFirstTeam);
        CreateButton(panel.transform, "CHANGE TEAM B",
            new Vector2(0.73f, 0.58f), setup.SelectNextSecondTeam);

        CreateButton(panel.transform, "T20",
            new Vector2(0.25f, 0.40f), setup.SelectT20);
        CreateButton(panel.transform, "ODI",
            new Vector2(0.50f, 0.40f), setup.SelectODI);
        CreateButton(panel.transform, "TEST",
            new Vector2(0.75f, 0.40f), setup.SelectTest);

        CreateButton(panel.transform, "TOSS",
            new Vector2(0.30f, 0.22f), setup.PerformToss);
        CreateButton(panel.transform, "START 4-TEAM CUP",
            new Vector2(0.70f, 0.22f), () =>
            {
                setup.CreateFourTeamTournamentAndStart();
                panel.SetActive(false);
                EnableMatchHud(canvas, panel);
            });

        CreateButton(panel.transform, "WINNER BAT",
            new Vector2(0.30f, 0.08f), () =>
            {
                if (!setup.IsTossReady) return;
                setup.TossWinnerChooseBat();
                panel.SetActive(false);
                EnableMatchHud(canvas, panel);
            });
        CreateButton(panel.transform, "WINNER BOWL",
            new Vector2(0.70f, 0.08f), () =>
            {
                if (!setup.IsTossReady) return;
                setup.TossWinnerChooseBowl();
                panel.SetActive(false);
                EnableMatchHud(canvas, panel);
            });
    }

    private static void EnableMatchHud(Transform canvas, GameObject setupPanel)
    {
        for (int i = 0; i < canvas.childCount; i++)
        {
            GameObject child = canvas.GetChild(i).gameObject;
            if (child != setupPanel && child.name != "PostMatchResultPanel")
                child.SetActive(true);
        }
    }

    private static Text CreateMenuText(Transform parent, string value, Vector2 anchor,
        Vector2 size, int fontSize)
    {
        GameObject textObject = new GameObject("MenuText", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        Text text = textObject.GetComponent<Text>();
        text.text = value;
        text.alignment = TextAnchor.MiddleCenter;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return text;
    }


    private static void CreatePostMatchMenu(Transform canvas, CricketPostMatchMenuController controller)
    {
        GameObject panel = new GameObject("PostMatchResultPanel",
            typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.12f, 0.20f);
        rect.anchorMax = new Vector2(0.88f, 0.80f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.015f, 0.035f, 0.07f, 0.98f);

        Text result = CreateMenuText(panel.transform, "MATCH RESULT",
            new Vector2(0.5f, 0.78f), new Vector2(1000f, 100f), 38);
        Text career = CreateMenuText(panel.transform, "CAREER SUMMARY",
            new Vector2(0.5f, 0.48f), new Vector2(1100f, 130f), 26);
        SetObjectReference(controller, "resultPanel", panel);
        SetObjectReference(controller, "resultText", result);
        SetObjectReference(controller, "careerText", career);

        CreateButton(panel.transform, "NEXT TOURNAMENT MATCH",
            new Vector2(0.35f, 0.16f), controller.StartNextTournamentFixture);
        CreateButton(panel.transform, "CLOSE",
            new Vector2(0.70f, 0.16f), controller.CloseResultPanel);
        panel.SetActive(false);
    }

    private static void CreateSwipeArea(Transform parent, ShotSelectionController shots)
    {
        GameObject swipeObject = new GameObject("SwipeBattingArea",
            typeof(RectTransform), typeof(Image), typeof(SwipeBattingInput));
        swipeObject.transform.SetParent(parent, false);

        RectTransform rect = swipeObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.04f, 0.20f);
        rect.anchorMax = new Vector2(0.96f, 0.82f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = swipeObject.GetComponent<Image>();
        image.color = new Color(1f, 1f, 1f, 0.01f);
        image.raycastTarget = true;

        SwipeBattingInput swipeInput = swipeObject.GetComponent<SwipeBattingInput>();
        SetObjectReference(swipeInput, "shotSelection", shots);
    }

    private static void CreateButton(Transform parent, string label, Vector2 anchor, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        bool setupButton = parent.name == "MatchSetupMenu";
        rect.sizeDelta = setupButton ? new Vector2(164f, 66f) : new Vector2(164f, 68f);
        rect.anchoredPosition = Vector2.zero;

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.08f, 0.16f, 0.28f, 0.92f);
        Button button = buttonObject.GetComponent<Button>();
        button.onClick.AddListener(action);

        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(buttonObject.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.fontSize = setupButton ? 20 : 24;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 14;
        text.resizeTextMaxSize = setupButton ? 22 : 26;
        text.color = Color.white;
    }

    private static void CreateRunOutZone(Vector3 position, MatchManager match,
        RunningBetweenWicketsController running)
    {
        GameObject zone = new GameObject("NonStrikerRunOutZone");
        zone.transform.position = position;
        BoxCollider collider = zone.AddComponent<BoxCollider>();
        collider.isTrigger = true;
        collider.size = new Vector3(1.3f, 1.8f, 0.6f);
        RunOutWicketZone runOut = zone.AddComponent<RunOutWicketZone>();
        SetObjectReference(runOut, "matchManager", match);
        SetObjectReference(runOut, "runningController", running);
    }

    private static void CreateStumpingZone(Vector3 position, MatchManager match,
        RunningBetweenWicketsController running)
    {
        GameObject zone = new GameObject("WicketkeeperStumpingZone");
        zone.transform.position = position;
        BoxCollider collider = zone.AddComponent<BoxCollider>();
        collider.isTrigger = true;
        collider.size = new Vector3(1.5f, 1.8f, 0.8f);
        StumpingWicketZone stumping = zone.AddComponent<StumpingWicketZone>();
        SetObjectReference(stumping, "matchManager", match);
        SetObjectReference(stumping, "runningController", running);
    }

    private static void CreateCatchFielder(string name, Vector3 position, MatchManager match)
    {
        GameObject fielder = CreatePlayer(name, position, new Color(0.9f, 0.72f, 0.12f));
        if (name == "Wicketkeeper")
            fielder.AddComponent<CricketWicketkeeperAI>();
        FielderAI fielderAI = fielder.AddComponent<FielderAI>();
        SetFloatValue(fielderAI, "groundHeight", 0f);
        GameObject catchArea = new GameObject("CatchTrigger");
        catchArea.transform.SetParent(fielder.transform);
        catchArea.transform.localPosition = new Vector3(0f, 0.8f, 0f);
        SphereCollider trigger = catchArea.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 1.25f;
        FielderCatchZone catchZone = catchArea.AddComponent<FielderCatchZone>();
        SetObjectReference(catchZone, "matchManager", match);
    }

    private static void CreateFielderThrowSetup(MatchManager match,
        RunningBetweenWicketsController running)
    {
        GameObject fielder = CreatePlayer("PrototypeFielder", new Vector3(4f, 0f, 0f), Color.yellow);
        FielderAI fielderAI = fielder.AddComponent<FielderAI>();
        SetFloatValue(fielderAI, "groundHeight", 0f);
        GameObject pickup = new GameObject("FielderPickupTrigger");
        pickup.transform.SetParent(fielder.transform);
        pickup.transform.localPosition = Vector3.zero;
        SphereCollider trigger = pickup.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 1.4f;
        FielderThrowController thrower = pickup.AddComponent<FielderThrowController>();
        SetObjectReference(thrower, "throwTarget", GameObject.Find("BowlerStumps").transform);
        SetObjectReference(thrower, "runningController", running);
    }

    private static Transform CreateCreaseMarker(string name, Vector3 position)
    {
        GameObject marker = new GameObject(name);
        marker.transform.position = position;
        return marker.transform;
    }

    private static void ConfigureBowlingProfiles(BowlingVariationController controller)
    {
        SerializedObject serialized = new SerializedObject(controller);
        SerializedProperty profiles = serialized.FindProperty("profiles");
        profiles.arraySize = 5;
        float[] speeds = { 26f, 24f, 17f, 18f, 20f };
        Vector3[] spins =
        {
            Vector3.zero,
            new Vector3(0f, 0f, 0.8f),
            new Vector3(0f, 8f, 0f),
            new Vector3(0f, -8f, 0f),
            Vector3.zero
        };
        float[] variation = { 0.01f, 0.08f, 0.04f, 0.04f, 0.02f };
        for (int i = 0; i < profiles.arraySize; i++)
        {
            SerializedProperty item = profiles.GetArrayElementAtIndex(i);
            item.FindPropertyRelative("type").enumValueIndex = i;
            item.FindPropertyRelative("speed").floatValue = speeds[i];
            item.FindPropertyRelative("spin").vector3Value = spins[i];
            item.FindPropertyRelative("variationAmount").floatValue = variation[i];
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateLighting()
    {
        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        light.color = new Color(1f, 0.96f, 0.88f);
        light.shadows = LightShadows.Soft;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        RenderSettings.ambientLight = new Color(0.34f, 0.39f, 0.48f);
        RenderSettings.ambientIntensity = 0.85f;
    }

    private static Material MakeMaterial(string name, Color color)
    {
        string path = "Assets/Materials";
        EnsureFolder(path);
        string materialPath = path + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, materialPath);
        }
        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }


    private static void SetBoolValue(Object target, string propertyName, bool value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property == null)
        {
            Debug.LogWarning("Serialized bool not found: " + propertyName + " on " + target.name);
            return;
        }
        property.boolValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetFloatValue(Object target, string propertyName, float value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property == null)
        {
            Debug.LogWarning("Serialized float not found: " + propertyName + " on " + target.name);
            return;
        }
        property.floatValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetObjectReference(Object target, string propertyName, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property == null)
        {
            Debug.LogWarning("Serialized field not found: " + propertyName + " on " + target.name);
            return;
        }
        property.objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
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
