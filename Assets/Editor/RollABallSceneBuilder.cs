using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Alat bantu editor: menyusun scene Roll-a-Ball sesuai langkah tutorial Unity Learn
// (Ground, Walls, Player, Camera, PickUp prefab, UI) + modifikasi platform lompat.
// Jalankan sekali lewat menu: Tools > Roll a Ball > Build Scene
public static class RollABallSceneBuilder
{
    const string ScenePath = "Assets/Scenes/MiniGame.unity";
    const string PrefabPath = "Assets/Prefabs/PickUp.prefab";

    [MenuItem("Tools/Roll a Ball/Build Scene")]
    public static void Build()
    {
        if (!UnityEditorInternal.InternalEditorUtility.tags.Contains("PickUp"))
            UnityEditorInternal.InternalEditorUtility.AddTag("PickUp");

        EnsureFolder("Assets/Materials");
        EnsureFolder("Assets/Prefabs");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var groundMat = MakeMaterial("Ground", new Color(0.25f, 0.45f, 0.75f));
        var wallMat = MakeMaterial("Wall", new Color(0.35f, 0.35f, 0.4f));
        var playerMat = MakeMaterial("Player", new Color(0.95f, 0.95f, 0.95f));
        var pickUpMat = MakeMaterial("PickUp", new Color(1f, 0.8f, 0.1f));
        var platformMat = MakeMaterial("Platform", new Color(0.85f, 0.35f, 0.3f));

        // Ground
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(2f, 1f, 2f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        // Walls
        var walls = new GameObject("Walls");
        MakeBox("West Wall", new Vector3(-10f, 1f, 0f), new Vector3(0.5f, 2f, 20.5f), wallMat, walls.transform);
        MakeBox("East Wall", new Vector3(10f, 1f, 0f), new Vector3(0.5f, 2f, 20.5f), wallMat, walls.transform);
        MakeBox("North Wall", new Vector3(0f, 1f, 10f), new Vector3(20.5f, 2f, 0.5f), wallMat, walls.transform);
        MakeBox("South Wall", new Vector3(0f, 1f, -10f), new Vector3(20.5f, 2f, 0.5f), wallMat, walls.transform);

        // Player
        var player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 0.5f, 0f);
        player.GetComponent<Renderer>().sharedMaterial = playerMat;
        player.AddComponent<Rigidbody>();
        var input = player.AddComponent<PlayerInput>();
        var actionsGuid = AssetDatabase.FindAssets("t:InputActionAsset").FirstOrDefault();
        if (actionsGuid != null)
            input.actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetDatabase.GUIDToAssetPath(actionsGuid));
        input.defaultActionMap = "Player";
        input.notificationBehavior = PlayerNotifications.SendMessages;
        var controller = player.AddComponent<PlayerController>();
        player.AddComponent<PlayerJump>();

        // Camera
        var cam = Camera.main.gameObject;
        cam.transform.position = new Vector3(0f, 10f, -10f);
        cam.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
        cam.AddComponent<CameraController>().player = player;

        // PickUp prefab
        var pickUpTemplate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pickUpTemplate.name = "PickUp";
        pickUpTemplate.tag = "PickUp";
        pickUpTemplate.transform.localScale = Vector3.one * 0.5f;
        pickUpTemplate.transform.rotation = Quaternion.Euler(45f, 45f, 45f);
        pickUpTemplate.GetComponent<BoxCollider>().isTrigger = true;
        pickUpTemplate.GetComponent<Renderer>().sharedMaterial = pickUpMat;
        pickUpTemplate.AddComponent<Rotator>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(pickUpTemplate, PrefabPath);
        Object.DestroyImmediate(pickUpTemplate);

        var pickUps = new GameObject("PickUps");
        // 10 PickUp melingkar di lantai
        for (int i = 0; i < 10; i++)
        {
            float a = i * Mathf.PI * 2f / 10f;
            PlacePickUp(prefab, new Vector3(Mathf.Cos(a) * 5f, 0.5f, Mathf.Sin(a) * 5f), pickUps.transform, i);
        }
        // MODIFIKASI: 2 PickUp di atas platform, hanya bisa diambil dengan melompat
        var platforms = new GameObject("JumpPlatforms");
        MakeBox("Platform A", new Vector3(7f, 0.5f, -7f), new Vector3(2f, 1f, 2f), platformMat, platforms.transform);
        MakeBox("Platform B", new Vector3(-7f, 0.5f, 7f), new Vector3(2f, 1f, 2f), platformMat, platforms.transform);
        PlacePickUp(prefab, new Vector3(7f, 1.5f, -7f), pickUps.transform, 10);
        PlacePickUp(prefab, new Vector3(-7f, 1.5f, 7f), pickUps.transform, 11);

        // UI
        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        var countText = MakeText("CountText", "Count: 0", 48, canvasGo.transform,
            new Vector2(0f, 1f), new Vector2(30f, -30f), TextAlignmentOptions.TopLeft);
        var winText = MakeText("WinText", "You Win!", 96, canvasGo.transform,
            new Vector2(0.5f, 0.5f), Vector2.zero, TextAlignmentOptions.Center);
        var hint = MakeText("HintText", "WASD: gerak   Space: lompat", 32, canvasGo.transform,
            new Vector2(0.5f, 0f), new Vector2(0f, 40f), TextAlignmentOptions.Bottom);

        controller.countText = countText;
        controller.winTextObject = winText.gameObject;

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Roll a Ball: scene dibuat di " + ScenePath);
    }

    static void PlacePickUp(GameObject prefab, Vector3 pos, Transform parent, int index)
    {
        var p = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        p.name = "PickUp (" + index + ")";
        p.transform.position = pos;
    }

    static GameObject MakeBox(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent);
        box.transform.position = pos;
        box.transform.localScale = scale;
        box.GetComponent<Renderer>().sharedMaterial = mat;
        return box;
    }

    static TextMeshProUGUI MakeText(string name, string text, float size, Transform parent,
        Vector2 anchor, Vector2 offset, TextAlignmentOptions align)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = offset;
        rt.sizeDelta = new Vector2(900f, 150f);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.alignment = align;
        tmp.color = Color.white;
        return tmp;
    }

    static Material MakeMaterial(string name, Color color)
    {
        string path = "Assets/Materials/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        mat.color = color;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder("Assets", path.Substring("Assets/".Length));
    }
}
