// Place in Assets/Editor/ObstacleCourseBuilder.cs
// Then run: Tools > Build Obstacle Course
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class ObstacleCourseBuilder
{
    [MenuItem("Tools/Build Obstacle Course")]
    public static void Build()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Prefabs");
        Directory.CreateDirectory("Assets/Materials");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Materials (URP Lit)
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        Material Mat(string name, Color c)
        {
            var m = new Material(lit) { color = c };
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            AssetDatabase.CreateAsset(m, $"Assets/Materials/{name}.mat");
            return m;
        }
        var groundMat   = Mat("Ground",   new Color(0.55f, 0.55f, 0.55f));
        var startMat    = Mat("Start",    new Color(0.2f, 0.8f, 0.3f));
        var finishMat   = Mat("Finish",   new Color(0.9f, 0.8f, 0.1f));
        var obstacleMat = Mat("Obstacle", new Color(0.85f, 0.25f, 0.2f));
        var accentMat   = Mat("ObstacleAccent", new Color(0.2f, 0.4f, 0.9f));

        // Helper
        GameObject Prim(PrimitiveType t, string name, Vector3 pos, Vector3 scale, Material m)
        {
            var go = GameObject.CreatePrimitive(t);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        // Ground, start, finish
        Prim(PrimitiveType.Cube, "Ground", new Vector3(0, -0.5f, 10), new Vector3(14, 1, 30), groundMat);
        Prim(PrimitiveType.Cube, "StartPad", new Vector3(0, 0.05f, -3), new Vector3(4, 0.1f, 3), startMat);
        Prim(PrimitiveType.Cube, "FinishPad", new Vector3(0, 0.05f, 23), new Vector3(4, 0.1f, 3), finishMat);

        // Obstacle 1: wall (cube) -> becomes the prefab
        var wall = Prim(PrimitiveType.Cube, "Obstacle_Wall", new Vector3(-2.5f, 1f, 3), new Vector3(5, 2, 1), obstacleMat);
        // keep MeshFilter, MeshRenderer, BoxCollider enabled (defaults)
        string prefabPath = "Assets/Prefabs/ObstacleWall.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(wall, prefabPath, InteractionMode.AutomatedAction);

        // Obstacle 2: second prefab instance, different position, shares material
        var wall2 = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        wall2.name = "Obstacle_Wall_2";
        wall2.transform.position = new Vector3(2.5f, 1f, 10);

        // Obstacle 3: customized (rotated, rescaled, different material)
        var bar = Prim(PrimitiveType.Cube, "Obstacle_RotatedBar", new Vector3(0, 0.75f, 16), new Vector3(6, 1.5f, 0.8f), accentMat);
        bar.transform.rotation = Quaternion.Euler(0, 30, 0);

        // Light
        var light = Object.FindFirstObjectByType<Light>();
        if (light != null)
        {
            light.transform.rotation = Quaternion.Euler(50, -30, 0);
            light.intensity = 1.2f;
        }

        // Camera (keeps AudioListener from default scene)
        var cam = Camera.main;
        cam.transform.position = new Vector3(0, 18, -12);
        cam.transform.rotation = Quaternion.Euler(55, 0, 0);
        cam.fieldOfView = 60;

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/ObstacleCourse.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("ObstacleCourse built and saved.");
    }
}
