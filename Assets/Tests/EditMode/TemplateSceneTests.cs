using NUnit.Framework;
using PhysicsPlayground;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

/// <summary>Checks the template scene and models are wired up as the Week 6 activity describes.</summary>
public class TemplateSceneTests
{
    const string ScenePath = "Assets/Scenes/PhysicsPlayground.unity";

    [SetUp] public void Open() => EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

    [Test] public void GameReferencesAreSet()
    {
        var game = Object.FindFirstObjectByType<PlaygroundGame>(FindObjectsInactive.Include);
        Assert.IsNotNull(game);
        Assert.IsNotNull(game.session); Assert.IsNotNull(game.xrOrigin); Assert.IsNotNull(game.arCamera);
        Assert.IsNotNull(game.planes); Assert.IsNotNull(game.raycasts); Assert.IsNotNull(game.anchors);
        Assert.IsNotNull(game.playArea); Assert.IsNotNull(game.interactor); Assert.IsNotNull(game.practiceMat);
        Assert.IsNotNull(game.interactor.landingMarker);
        Assert.IsFalse(game.xrOrigin.activeSelf, "AR starts from the Start button, not on load.");
    }

    [Test] public void DetectedPlanesHaveColliders()
    {
        var game = Object.FindFirstObjectByType<PlaygroundGame>(FindObjectsInactive.Include);
        var prefab = game.planes.planePrefab;
        Assert.IsNotNull(prefab.GetComponent<ARPlaneMeshVisualizer>());
        Assert.IsNotNull(prefab.GetComponent<MeshCollider>(), "Planes need a MeshCollider for objects to land on them.");
        Assert.IsNotNull(prefab.GetComponent<PlaneVisual>());
    }

    [Test] public void PlayAreaHasFloorAndMarkingsButNoObjects()
    {
        var area = Object.FindFirstObjectByType<PlayArea>(FindObjectsInactive.Include);
        Assert.AreEqual(Vector3.one, area.transform.localScale);
        var floor = area.transform.Find("Floor proxy");
        Assert.IsNotNull(floor.GetComponent<PlaySurface>());
        var box = floor.GetComponent<BoxCollider>();
        Assert.AreEqual(0f, box.bounds.max.y, 0.001f, "The floor proxy's top is at the Play Area origin.");
        Assert.AreEqual(floor.GetComponent<Renderer>(), area.floorShadow);
        Assert.AreEqual(new Vector3(0, 0, 2.4f), area.pinSpot.localPosition - Vector3.up * 0.003f);
        Assert.AreEqual(0, area.Objects.Length, "Students add the pin and ball themselves.");
        foreach (var marking in area.transform.Find("Lane markings").GetComponentsInChildren<Transform>())
            Assert.IsNull(marking.GetComponent<Collider>(), marking.name + " should not get in the way of physics.");
    }

    [Test] public void ModelsAreRealSizeAndVisualOnly()
    {
        var pin = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Bowling Pin.prefab");
        var ball = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Bowling Ball.prefab");
        var bounds = pin.GetComponent<MeshFilter>().sharedMesh.bounds;
        Assert.AreEqual(0.381f, bounds.size.y, 0.001f);
        Assert.AreEqual(0f, bounds.min.y, 0.001f, "The pin's pivot is at its base.");
        Assert.AreEqual(0.121f, bounds.size.x, 0.002f);
        Assert.AreEqual(2, pin.GetComponent<MeshRenderer>().sharedMaterials.Length);
        Assert.AreEqual(0.218f, ball.transform.localScale.x, 0.0001f);
        var hull = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Models/Bowling pin collider.asset");
        Assert.Less(hull.triangles.Length / 3, 255, "The collider mesh fits within a convex hull's face limit.");
        Assert.AreEqual(0.381f, hull.bounds.size.y, 0.001f);
        foreach (var model in new[] { pin, ball })
        {
            Assert.IsNull(model.GetComponent<Collider>(), model.name);
            Assert.IsNull(model.GetComponent<Rigidbody>(), model.name);
            Assert.IsNull(model.GetComponent<Grabbable>(), model.name);
        }
    }

    [Test] public void TemplateSceneIsInTheBuild()
    {
        Assert.IsTrue(System.Array.Exists(EditorBuildSettings.scenes, s => s.path == ScenePath));
    }
}
