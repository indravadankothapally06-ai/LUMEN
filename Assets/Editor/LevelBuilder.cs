using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public static class LevelBuilder
{
    const string LevelFolder = "Assets/Scenes/Levels";
    const string PlayerPrefabPath = "Assets/Prefabs/Player/Player.prefab";
    static Material floorM, wallM, mirrorM, recvM, doorM, switchM, srcM, exitM, beamM;

    [MenuItem("LUMEN/Build All Levels")]
    public static void BuildAll()
    {
        GameObject ui = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/GameUI.prefab");
        if (ui == null)
        {
            EditorUtility.DisplayDialog("LUMEN", "Missing Assets/Prefabs/GameUI.prefab. Drag GameCanvas from Puzzle_TestScene into Assets/Prefabs and rename it GameUI.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!AssetDatabase.IsValidFolder(LevelFolder)) AssetDatabase.CreateFolder("Assets/Scenes", "Levels");

        bool hasPlayerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath) != null;

        for (int n = 1; n <= 3; n++) BuildLevel(n, ui);

        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>();
        if (System.IO.File.Exists("Assets/Scenes/MainMenu.unity"))
            list.Add(new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true));
        for (int i = 1; i <= 3; i++)
            list.Add(new EditorBuildSettingsScene(LevelFolder + "/Level_0" + i + ".unity", true));
        EditorBuildSettings.scenes = list.ToArray();

        AssetDatabase.SaveAssets();
        string msg = "Built Level_01, Level_02, Level_03 and updated the build list.";
        if (!hasPlayerPrefab) msg += "\n\nPlayer prefab not found at " + PlayerPrefabPath + ", so the temporary SimplePlayer was used.";
        EditorUtility.DisplayDialog("LUMEN", msg, "OK");
    }

    static Material Mat(string name, Color c)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Standard"));
            m.color = c;
            AssetDatabase.CreateAsset(m, path);
        }
        return m;
    }

    static GameObject Box(string name, Vector3 pos, Vector3 scale, Material m)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name;
        g.transform.position = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    static void Source(string name, Vector3 pos, float yaw)
    {
        GameObject g = new GameObject(name);
        g.transform.position = pos;
        g.transform.rotation = Quaternion.Euler(0, yaw, 0);
        GameObject vis = GameObject.CreatePrimitive(PrimitiveType.Cube);
        vis.name = "Body";
        Object.DestroyImmediate(vis.GetComponent<Collider>());
        vis.transform.SetParent(g.transform, false);
        vis.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        vis.GetComponent<Renderer>().sharedMaterial = srcM;
        g.AddComponent<LightBeam>();
        LineRenderer lr = g.GetComponent<LineRenderer>();
        lr.sharedMaterial = beamM;
        lr.startWidth = 0.15f;
        lr.endWidth = 0.15f;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    static void Mirror(string name, Vector3 pos, float yaw)
    {
        GameObject g = new GameObject(name);
        g.transform.position = pos;
        g.transform.rotation = Quaternion.Euler(0, yaw, 0);
        GameObject glass = GameObject.CreatePrimitive(PrimitiveType.Cube);
        glass.name = "Glass";
        glass.transform.SetParent(g.transform, false);
        glass.transform.localScale = new Vector3(2, 2, 0.1f);
        glass.GetComponent<Renderer>().sharedMaterial = mirrorM;
        glass.AddComponent<MirrorSurface>();
        g.AddComponent<MirrorRotator>();
    }

    static LightReceiver Receiver(Vector3 pos, Vector3 scale)
    {
        return Box("Receiver", pos, scale, recvM).AddComponent<LightReceiver>();
    }

    static SwitchController Switch(Vector3 pos)
    {
        return Box("Switch", pos, new Vector3(0.6f, 1f, 0.6f), switchM).AddComponent<SwitchController>();
    }

    static void Door(LightReceiver[] r, SwitchController[] s)
    {
        GameObject d = Box("ExitDoor", new Vector3(0, 2, 10), new Vector3(4, 4, 0.5f), doorM);
        DoorController dc = d.AddComponent<DoorController>();
        dc.receivers = r;
        dc.switches = s;
    }

    static string[] HintsFor(int n)
    {
        if (n == 1)
            return new[]
            {
                "Stand near the mirror and press Q or E to rotate it.",
                "Aim the beam at the receiver on the far wall to open the door.",
                "Walk into the green zone behind the door to finish."
            };
        if (n == 2)
            return new[]
            {
                "The divider wall has a gap. Aim the first mirror's beam through it.",
                "The second mirror must send the beam into the receiver.",
                "The door needs the receiver lit AND the red switch on. Press E at the switch."
            };
        return new[]
        {
            "Two beams, two receivers. Both receivers must be lit.",
            "Each beam has its own mirror. Rotate them with Q or E.",
            "The switch in the centre must also be on."
        };
    }

    static void BuildLevel(int n, GameObject uiPrefab)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        floorM = Mat("Floor_Mat", new Color(0.72f, 0.74f, 0.78f));
        wallM = Mat("Wall_Mat", new Color(0.25f, 0.28f, 0.36f));
        mirrorM = Mat("Mirror_Mat", new Color(0.6f, 0.9f, 1f));
        recvM = Mat("Receiver_Mat", Color.gray);
        doorM = Mat("Door_Mat", new Color(0.85f, 0.5f, 0.1f));
        switchM = Mat("Switch_Mat", Color.red);
        srcM = Mat("Source_Mat", new Color(0.1f, 0.1f, 0.1f));
        exitM = Mat("Exit_Mat", new Color(0.2f, 0.9f, 0.4f));
        beamM = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Beam_Mat.mat");
        if (beamM == null) beamM = Mat("Beam_Mat", Color.yellow);

        // Light
        GameObject lg = new GameObject("Directional Light");
        Light light = lg.AddComponent<Light>();
        light.type = LightType.Directional;
        light.shadows = LightShadows.Soft;
        lg.transform.rotation = Quaternion.Euler(50, -30, 0);

        // Room
        Box("Floor", new Vector3(0, -0.25f, 0), new Vector3(20, 0.5f, 30), floorM);
        Box("Wall_Left", new Vector3(-10, 2, 0), new Vector3(0.5f, 4, 30), wallM);
        Box("Wall_Right", new Vector3(10, 2, 0), new Vector3(0.5f, 4, 30), wallM);
        Box("Wall_Back", new Vector3(0, 2, 15), new Vector3(20.5f, 4, 0.5f), wallM);
        Box("Wall_Front", new Vector3(0, 2, -15), new Vector3(20.5f, 4, 0.5f), wallM);
        Box("DoorWall_Left", new Vector3(-6, 2, 10), new Vector3(8, 4, 0.5f), wallM);
        Box("DoorWall_Right", new Vector3(6, 2, 10), new Vector3(8, 4, 0.5f), wallM);

        // Exit zone behind the door
        GameObject zone = Box("ExitZone", new Vector3(0, 2, 12.5f), new Vector3(4, 4, 3), exitM);
        zone.GetComponent<Renderer>().enabled = false;
        zone.GetComponent<BoxCollider>().isTrigger = true;
        zone.AddComponent<ExitTrigger>();
        GameObject marker = Box("ExitMarker", new Vector3(0, 0.02f, 12.5f), new Vector3(4, 0.04f, 3), exitM);
        Object.DestroyImmediate(marker.GetComponent<Collider>());

        // Player: Person B's prefab if it exists, otherwise the temporary SimplePlayer
        GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        GameObject player;
        if (playerPrefab != null)
        {
            player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = new Vector3(0, 0.95f, -12);
            player.transform.rotation = Quaternion.identity;
        }
        else
        {
            player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = new Vector3(0, 0.95f, -12);
            CharacterController cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.4f;
            GameObject camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            camGO.AddComponent<Camera>();
            camGO.AddComponent<AudioListener>();
            camGO.transform.SetParent(player.transform, false);
            camGO.transform.localPosition = new Vector3(0, 0.7f, 0);
            player.AddComponent<SimplePlayer>();
        }

        // Puzzle
        if (n == 1)
        {
            Source("LightSource", new Vector3(-8, 1, -6), 90);
            Mirror("Mirror_1", new Vector3(6, 1, -6), 165);
            LightReceiver r = Receiver(new Vector3(6, 1, 8.5f), new Vector3(3, 1.5f, 0.3f));
            Door(new[] { r }, null);
        }
        else if (n == 2)
        {
            // Divider wall with a gap at x 2.5 to 5.5, so Mirror_1 must aim through
            // the gap at Mirror_2, and only Mirror_2 can reach the receiver.
            Box("Divider_L", new Vector3(-3.75f, 2, -2), new Vector3(12.5f, 4, 0.5f), wallM);
            Box("Divider_R", new Vector3(7.75f, 2, -2), new Vector3(4.5f, 4, 0.5f), wallM);

            Source("LightSource", new Vector3(-8, 1, -6), 90);
            Mirror("Mirror_1", new Vector3(4, 1, -6), 165);
            Mirror("Mirror_2", new Vector3(4, 1, 2), 60);
            LightReceiver r = Receiver(new Vector3(9.3f, 1, 2), new Vector3(0.3f, 1.5f, 3));
            SwitchController s = Switch(new Vector3(-8, 0.5f, 6));
            Door(new[] { r }, new[] { s });
        }
        else
        {
            Source("LightSource_A", new Vector3(-8, 1, -10), 90);
            Source("LightSource_B", new Vector3(8, 1, -10), 270);
            Mirror("Mirror_A", new Vector3(-3, 1, -10), 165);
            Mirror("Mirror_B", new Vector3(3, 1, -10), 90);
            LightReceiver ra = Receiver(new Vector3(-3, 1, 8.5f), new Vector3(3, 1.5f, 0.3f));
            LightReceiver rb = Receiver(new Vector3(3, 1, 8.5f), new Vector3(3, 1.5f, 0.3f));
            SwitchController s = Switch(new Vector3(0, 0.5f, 2));
            Box("Pillar_L", new Vector3(-7, 2, 0), new Vector3(1, 4, 1), wallM);
            Box("Pillar_R", new Vector3(7, 2, 0), new Vector3(1, 4, 1), wallM);
            Door(new[] { ra, rb }, new[] { s });
        }

        // Managers and UI
        LevelManager lm = new GameObject("LevelManager").AddComponent<LevelManager>();
        lm.nextSceneName = n < 3 ? "Level_0" + (n + 1) : "";
        PrefabUtility.InstantiatePrefab(uiPrefab);

        // Person B's settings and hint managers (only added if the player prefab didn't already include them)
        GameObject mgr = new GameObject("GameManagers");
        if (Object.FindFirstObjectByType<GameplayManager>() == null)
            mgr.AddComponent<GameplayManager>();
        if (Object.FindFirstObjectByType<GamePolishManager>() == null)
        {
            GamePolishManager gp = mgr.AddComponent<GamePolishManager>();
            gp.hints = HintsFor(n);
        }

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        es.AddComponent<InputSystemUIInputModule>();
#else
        es.AddComponent<StandaloneInputModule>();
#endif

        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), LevelFolder + "/Level_0" + n + ".unity");
    }
}