using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelPolish
{
    [MenuItem("LUMEN/Polish Levels")]
    public static void Polish()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        StyleMaterials();
        for (int n = 1; n <= 3; n++)
        {
            string path = "Assets/Scenes/Levels/Level_0" + n + ".unity";
            if (!System.IO.File.Exists(path)) continue;
            Scene sc = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            StyleScene();
            EditorSceneManager.MarkSceneDirty(sc);
            EditorSceneManager.SaveScene(sc);
        }
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("LUMEN", "Polished Level_01 to Level_03.", "OK");
    }

    static void Tweak(string name, Color c, float metal, float smooth, Color emit)
    {
        Material m = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/" + name + ".mat");
        if (m == null) return;
        m.color = c;
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metal);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
        if (emit != Color.black)
        {
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            m.SetColor("_EmissionColor", emit);
        }
        EditorUtility.SetDirty(m);
    }

    static void StyleMaterials()
    {
        Tweak("Floor_Mat", new Color(0.16f, 0.18f, 0.24f), 0.2f, 0.65f, Color.black);
        Tweak("Wall_Mat", new Color(0.10f, 0.12f, 0.18f), 0f, 0.3f, Color.black);
        Tweak("Mirror_Mat", new Color(0.75f, 0.95f, 1f), 1f, 0.95f, new Color(0.05f, 0.2f, 0.28f));
        Tweak("Door_Mat", new Color(0.9f, 0.45f, 0.08f), 0.3f, 0.5f, new Color(0.35f, 0.15f, 0.02f));
        Tweak("Source_Mat", new Color(0.08f, 0.08f, 0.1f), 0.5f, 0.6f, new Color(0f, 0.35f, 0.5f));
        Tweak("Exit_Mat", new Color(0.2f, 0.9f, 0.4f), 0f, 0.4f, new Color(0.1f, 0.9f, 0.3f));
        Tweak("Switch_Mat", Color.red, 0f, 0.5f, new Color(0.5f, 0f, 0f));

        Material beam = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Beam_Mat.mat");
        Shader add = Shader.Find("Legacy Shaders/Particles/Additive");
        if (beam != null && add != null)
        {
            beam.shader = add;
            beam.SetColor("_TintColor", new Color(0.3f, 0.85f, 1f, 0.9f));
            EditorUtility.SetDirty(beam);
        }
    }

    static void AddGlow(GameObject g, Color col, float range, float intensity, Vector3 localPos)
    {
        if (g.transform.Find("Glow") != null) return;
        GameObject o = new GameObject("Glow");
        o.transform.SetParent(g.transform, false);
        o.transform.localPosition = localPos;
        Light l = o.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = col;
        l.range = range;
        l.intensity = intensity;
    }

    static void StyleScene()
    {
        Color dark = new Color(0.04f, 0.06f, 0.11f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.16f, 0.19f, 0.28f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = dark;
        RenderSettings.fogDensity = 0.02f;

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = dark;
        }

        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (l.type != LightType.Directional) continue;
            l.intensity = 0.7f;
            l.color = new Color(0.8f, 0.9f, 1f);
        }

        foreach (LightBeam b in Object.FindObjectsByType<LightBeam>(FindObjectsSortMode.None))
            AddGlow(b.gameObject, new Color(0.3f, 0.85f, 1f), 7f, 2f, Vector3.zero);

        GameObject door = GameObject.Find("ExitDoor");
        if (door != null) AddGlow(door, new Color(1f, 0.55f, 0.15f), 8f, 1.5f, new Vector3(0, 0, -4f));
    }
}