using System.Collections.Generic;
using System.IO;
using PhysicsPlayground;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Unity.XR.CoreUtils;

public static class PhysicsPlaygroundSetup
{
    public const string ScenePath = "Assets/Scenes/PhysicsPlayground.unity";
    public const string PlanePrefabPath = "Assets/Prefabs/Detected plane.prefab";
    public const string PinModelPath = "Assets/Models/Bowling Pin.prefab";
    public const string BallModelPath = "Assets/Models/Bowling Ball.prefab";
    public const string PinMeshPath = "Assets/Models/Bowling pin mesh.asset";
    public const string PinColliderPath = "Assets/Models/Bowling pin collider.asset";
    public const string RingMeshPath = "Assets/Models/Ring mesh.asset";

    // Real sizes, in metres: a ten-pin ball is 21.8 cm across and a pin is 38.1 cm tall.
    public const float BallDiameter = 0.218f;
    public const float PinHeight = 0.381f;
    public const float LaneWidth = 1.05f;
    public static readonly Vector3 PinSpot = new Vector3(0, 0, 2.4f);

    [MenuItem("Week 6/Create or repair template scene")]
    public static void CreateScene()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (var folder in new[] { "Assets/Scenes", "Assets/Materials", "Assets/Prefabs", "Assets/Models" })
            Directory.CreateDirectory(folder);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var arSession = new GameObject("AR Session", typeof(ARSession), typeof(ARInputManager));
        arSession.GetComponent<ARSession>().enabled = false;
        var originObject = new GameObject("XR Origin", typeof(XROrigin));
        var offset = new GameObject("Camera Offset");
        offset.transform.SetParent(originObject.transform, false);
        var cameraObject = new GameObject("AR Camera", typeof(Camera), typeof(ARCameraManager), typeof(ARCameraBackground),
            typeof(TrackedPoseDriver), typeof(AudioListener));
        cameraObject.transform.SetParent(offset.transform, false);
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black; camera.nearClipPlane = 0.02f; camera.farClipPlane = 30;
        var poseDriver = cameraObject.GetComponent<TrackedPoseDriver>();
        var positionInput = new InputAction("Position", InputActionType.Value, "<XRHMD>/centerEyePosition", expectedControlType: "Vector3");
        positionInput.AddBinding("<HandheldARInputDevice>/devicePosition");
        var rotationInput = new InputAction("Rotation", InputActionType.Value, "<XRHMD>/centerEyeRotation", expectedControlType: "Quaternion");
        rotationInput.AddBinding("<HandheldARInputDevice>/deviceRotation");
        poseDriver.positionInput = new InputActionProperty(positionInput);
        poseDriver.rotationInput = new InputActionProperty(rotationInput);
        // HandheldARInputDevice exposes pose only. Session state decides what is shown.
        poseDriver.ignoreTrackingState = true;

        var origin = originObject.GetComponent<XROrigin>();
        origin.Camera = camera; origin.CameraFloorOffsetObject = offset; origin.CameraYOffset = 0;
        origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Device;
        var planeManager = originObject.AddComponent<ARPlaneManager>();
        planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal | PlaneDetectionMode.Vertical;
        planeManager.planePrefab = PlanePrefab();
        var raycastManager = originObject.AddComponent<ARRaycastManager>();
        var anchorManager = originObject.AddComponent<ARAnchorManager>();

        var light = new GameObject("Key light", typeof(Light)).GetComponent<Light>();
        light.type = LightType.Directional; light.intensity = 1.1f;
        light.shadows = LightShadows.Soft; light.shadowStrength = 0.8f;
        // Steep, so each object's shadow sits under it and shows where it will land.
        light.transform.rotation = Quaternion.Euler(65, -30, 0);
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.6f, 0.66f, 0.74f);

        var ring = RingMesh();
        var marking = MaterialAsset("Lane marking", "Sprites/Default", new Color(1f, 1f, 1f, 0.55f), 0f);
        var landing = MaterialAsset("Landing marker", "Sprites/Default", new Color(0.3f, 1f, 0.8f, 0.9f), 0f);

        var manager = new GameObject("Physics Playground");
        var interactor = manager.AddComponent<GrabInteractor>();
        interactor.landingMarker = Flat("Landing marker", manager.transform, ring, landing, Vector3.zero, Vector3.one * 0.1f).transform;
        var game = manager.AddComponent<PlaygroundGame>();
        game.arCamera = camera; game.session = arSession.GetComponent<ARSession>(); game.xrOrigin = originObject;
        game.planes = planeManager; game.raycasts = raycastManager; game.anchors = anchorManager;
        game.interactor = interactor;
        game.practiceMat = MaterialAsset("Practice room", "Standard", Color.white, 0.15f);
        game.playArea = CreatePlayArea(ring, marking);

        CreateModels();

        // Start AR explicitly after the safety card; inactive objects also keep Editor practice provider-free.
        originObject.SetActive(false);
        arSession.SetActive(false);
        EditorSceneManager.SaveScene(scene, ScenePath);
        var scenes = new List<EditorBuildSettingsScene>();
        foreach (var entry in EditorBuildSettings.scenes) if (entry.path != ScenePath) scenes.Add(entry);
        scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("Week 6 template scene is ready.");
    }

    static PlayArea CreatePlayArea(Mesh ring, Material marking)
    {
        var root = new GameObject("Play Area");
        var area = root.AddComponent<PlayArea>();

        // Invisible floor under the lane. Detected floor planes can be patchy, so this catches anything
        // that would fall through a gap, and it draws the virtual objects' shadows on the real floor.
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor proxy";
        floor.transform.SetParent(root.transform, false);
        floor.transform.localPosition = new Vector3(0, -0.05f, 1.2f);
        floor.transform.localScale = new Vector3(2.4f, 0.1f, 4.4f);
        floor.AddComponent<PlaySurface>();
        var shadow = floor.GetComponent<MeshRenderer>();
        shadow.sharedMaterial = ShadowMaterial();
        area.floorShadow = shadow;

        var markings = new GameObject("Lane markings").transform;
        markings.SetParent(root.transform, false);
        float start = -0.3f, end = PinSpot.z + 0.45f;
        Strip("Left edge", markings, marking, new Vector3(-LaneWidth / 2, 0, (start + end) / 2), new Vector2(0.02f, end - start));
        Strip("Right edge", markings, marking, new Vector3(LaneWidth / 2, 0, (start + end) / 2), new Vector2(0.02f, end - start));
        Strip("Foul line", markings, marking, new Vector3(0, 0, -0.15f), new Vector2(LaneWidth, 0.02f));
        Flat("Ball start", markings, ring, marking, Vector3.zero, Vector3.one * 0.26f);
        area.pinSpot = Flat("Pin spot", markings, ring, marking, PinSpot, Vector3.one * 0.1f).transform;
        return area;
    }

    static void Strip(string name, Transform parent, Material material, Vector3 position, Vector2 size)
    {
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = name;
        Object.DestroyImmediate(quad.GetComponent<Collider>());
        quad.transform.SetParent(parent, false);
        quad.transform.localPosition = position + Vector3.up * 0.003f;
        quad.transform.localRotation = Quaternion.Euler(90, 0, 0);
        quad.transform.localScale = new Vector3(size.x, size.y, 1);
        Quiet(quad.GetComponent<MeshRenderer>(), material);
    }

    static GameObject Flat(string name, Transform parent, Mesh mesh, Material material, Vector3 position, Vector3 scale)
    {
        var flat = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        flat.transform.SetParent(parent, false);
        flat.transform.localPosition = position + Vector3.up * 0.003f;
        flat.transform.localScale = scale;
        flat.GetComponent<MeshFilter>().sharedMesh = mesh;
        Quiet(flat.GetComponent<MeshRenderer>(), material);
        return flat;
    }

    static void Quiet(MeshRenderer renderer, Material material)
    {
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = false;
    }

    /// <summary>Visual-only pin and ball at real size. Students add the physics components.</summary>
    static void CreateModels()
    {
        var pin = new GameObject("Bowling Pin", typeof(MeshFilter), typeof(MeshRenderer));
        pin.GetComponent<MeshFilter>().sharedMesh = PinMesh();
        pin.GetComponent<MeshRenderer>().sharedMaterials = new[]
        {
            MaterialAsset("Pin", "Standard", new Color(0.96f, 0.95f, 0.92f), 0.75f),
            MaterialAsset("Pin stripe", "Standard", new Color(0.78f, 0.08f, 0.1f), 0.75f)
        };
        PrefabUtility.SaveAsPrefabAsset(pin, PinModelPath);
        PinColliderMesh();
        Object.DestroyImmediate(pin);

        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Bowling Ball";
        Object.DestroyImmediate(ball.GetComponent<Collider>());
        ball.transform.localScale = Vector3.one * BallDiameter;
        ball.GetComponent<MeshRenderer>().sharedMaterial = MaterialAsset("Ball", "Standard", new Color(0.1f, 0.2f, 0.62f), 0.9f);
        PrefabUtility.SaveAsPrefabAsset(ball, BallModelPath);
        Object.DestroyImmediate(ball);
    }

    /// <summary>A lathed ten-pin profile, pivot at the base, with the two neck stripes as a second submesh.</summary>
    static Mesh PinMesh()
    {
        // (height, radius) in metres, from the centre of the base to the top of the head.
        var profile = new Vector2[]
        {
            new(0f, 0f), new(0f, 0.026f), new(0.004f, 0.03f), new(0.02f, 0.037f), new(0.05f, 0.05f),
            new(0.085f, 0.058f), new(0.114f, 0.0605f), new(0.145f, 0.058f), new(0.175f, 0.05f), new(0.2f, 0.039f),
            new(0.226f, 0.028f), new(0.236f, 0.025f), new(0.246f, 0.0235f), new(0.256f, 0.0235f), new(0.272f, 0.026f),
            new(0.295f, 0.031f), new(0.318f, 0.0325f), new(0.338f, 0.031f), new(0.356f, 0.026f), new(0.37f, 0.018f),
            new(0.378f, 0.009f), new(PinHeight, 0f)
        };
        return SaveMesh(Lathe("Bowling pin", profile, 40, y => (y > 0.226f && y < 0.236f) || (y > 0.246f && y < 0.256f)), PinMeshPath);
    }

    /// <summary>
    /// A much coarser pin for a convex MeshCollider: physics needs the outline, not the detail, and a
    /// convex hull is limited to 255 faces. It keeps the flat base, so the pin can stand up.
    /// </summary>
    static Mesh PinColliderMesh()
    {
        var profile = new Vector2[]
        {
            new(0f, 0f), new(0f, 0.026f), new(0.05f, 0.05f), new(0.114f, 0.0605f), new(0.175f, 0.05f),
            new(0.3f, 0.032f), new(0.356f, 0.026f), new(PinHeight, 0f)
        };
        return SaveMesh(Lathe("Bowling pin collider", profile, 12, null), PinColliderPath);
    }

    /// <summary>Spins a (height, radius) profile around the y axis. Bands where stripe(height) is true go in submesh 1.</summary>
    static Mesh Lathe(string name, Vector2[] profile, int sides, System.Func<float, bool> stripe)
    {
        var vertices = new List<Vector3>();
        foreach (var point in profile)
            for (int j = 0; j < sides; j++)
            {
                float angle = j * Mathf.PI * 2f / sides;
                vertices.Add(new Vector3(Mathf.Cos(angle) * point.y, point.x, Mathf.Sin(angle) * point.y));
            }
        var body = new List<int>();
        var stripes = new List<int>();
        for (int i = 0; i < profile.Length - 1; i++)
        {
            float middle = (profile[i].x + profile[i + 1].x) * 0.5f;
            var target = stripe != null && stripe(middle) ? stripes : body;
            for (int j = 0; j < sides; j++)
            {
                int a = i * sides + j, b = i * sides + (j + 1) % sides;
                int c = a + sides, d = b + sides;
                target.AddRange(new[] { a, c, d, a, d, b });
            }
        }
        var mesh = new Mesh { name = name };
        mesh.SetVertices(vertices);
        mesh.subMeshCount = stripe != null ? 2 : 1;
        mesh.SetTriangles(body, 0);
        if (stripe != null) mesh.SetTriangles(stripes, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    /// <summary>A flat ring one unit across, lying on the XZ plane.</summary>
    static Mesh RingMesh()
    {
        const int sides = 48;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int j = 0; j < sides; j++)
        {
            float angle = j * Mathf.PI * 2f / sides;
            var direction = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            vertices.Add(direction * 0.5f);
            vertices.Add(direction * 0.4f);
            int a = j * 2, b = a + 1, c = (a + 2) % (sides * 2), d = c + 1;
            triangles.AddRange(new[] { a, b, c, b, d, c });
        }
        var mesh = new Mesh { name = "Ring" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        return SaveMesh(mesh, RingMeshPath);
    }

    static Mesh SaveMesh(Mesh mesh, string path)
    {
        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing == null) { AssetDatabase.CreateAsset(mesh, path); return mesh; }
        EditorUtility.CopySerialized(mesh, existing);
        Object.DestroyImmediate(mesh);
        return existing;
    }

    static GameObject PlanePrefab()
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Detected plane.mat");
        if (material == null)
        {
            material = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(material, "Assets/Materials/Detected plane.mat");
        }
        // Standard shader in Fade mode, so detected surfaces tint the camera image without hiding it.
        material.color = PlaneVisual.Horizontal;
        material.SetFloat("_Mode", 2);
        material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);
        material.DisableKeyword("_ALPHATEST_ON"); material.EnableKeyword("_ALPHABLEND_ON"); material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        material.SetFloat("_Glossiness", 0f);
        material.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(material);

        // The MeshCollider is what makes this mixed reality: ARPlaneMeshVisualizer fills it with the
        // plane's shape, so virtual objects land on real floors and tables and bounce off real walls.
        var plane = new GameObject("Detected plane", typeof(ARPlane), typeof(MeshFilter), typeof(MeshRenderer),
            typeof(MeshCollider), typeof(ARPlaneMeshVisualizer), typeof(PlaneVisual));
        var renderer = plane.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = false;
        var prefab = PrefabUtility.SaveAsPrefabAsset(plane, PlanePrefabPath);
        Object.DestroyImmediate(plane);
        return prefab;
    }

    static Material ShadowMaterial()
    {
        const string path = "Assets/Materials/Floor shadow.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Physics Playground/Shadow Only"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetFloat("_ShadowStrength", 0.5f);
        EditorUtility.SetDirty(material);
        return material;
    }

    static Material MaterialAsset(string name, string shader, Color colour, float gloss)
    {
        string path = "Assets/Materials/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = colour;
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", gloss);
        EditorUtility.SetDirty(material);
        return material;
    }
}
