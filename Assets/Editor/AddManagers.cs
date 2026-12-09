using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AddManagers
{
    [MenuItem("LUMEN/Add Managers To Levels")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        for (int n = 1; n <= 3; n++)
        {
            string path = "Assets/Scenes/Levels/Level_0" + n + ".unity";
            if (!System.IO.File.Exists(path)) continue;

            Scene sc = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

            GameObject mgr = GameObject.Find("GameManagers");
            if (mgr == null) mgr = new GameObject("GameManagers");

            if (Object.FindAnyObjectByType<GameplayManager>() == null)
                mgr.AddComponent<GameplayManager>();

            if (Object.FindAnyObjectByType<GamePolishManager>() == null)
            {
                GamePolishManager gp = mgr.AddComponent<GamePolishManager>();
                gp.hints = HintsFor(n);
            }

            EditorSceneManager.MarkSceneDirty(sc);
            EditorSceneManager.SaveScene(sc);
        }

        EditorUtility.DisplayDialog("LUMEN", "Added GameManagers to Level_01 to Level_03. Your art was not touched.", "OK");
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
}