using System.Collections;
using NUnit.Framework;
using PhysicsPlayground;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// Plays the template in Editor practice with a ball and pin added at runtime the way Activity 2 adds
/// them. It drives the interactor directly, so it checks the physics but not touch input or AR tracking.
/// </summary>
public class CarryDropRollTests
{
    const string ScenePath = "Assets/Scenes/PhysicsPlayground.unity";
    static readonly Vector3 TableTop = new Vector3(-1.7f, 0.75f, 1.2f);
    PlaygroundGame game;
    GrabInteractor hand;
    Camera view;

    [UnitySetUp] public IEnumerator Load()
    {
#if UNITY_EDITOR
        yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#endif
        yield return null; yield return null;
        game = Object.FindFirstObjectByType<PlaygroundGame>();
        hand = game.interactor; view = game.arCamera;
        game.BeginPlaying();
        view.transform.SetPositionAndRotation(new Vector3(0, 1.4f, -1.4f), Quaternion.Euler(30, 0, 0));
        game.PlaceAt(new Pose(Vector3.zero, Quaternion.identity));
        Assert.IsTrue(game.Placed);
    }

    [UnityTest] public IEnumerator SlowReleaseDropsTheBallOntoTheTable()
    {
        var ball = Ball(game.playArea.transform);
        yield return new WaitForSeconds(0.5f);
        Assert.AreEqual(0.109f, ball.transform.position.y, 0.01f, "The ball rests on the floor proxy.");

        Assert.IsTrue(hand.TryGrab(Screen(ball.transform.position)));
        yield return Carry(new Vector3(0, 0, 0.3f), TableTop, 1.2f);
        yield return Carry(TableTop, TableTop, 0.4f);
        Assert.IsFalse(hand.Release(), "Letting go with a still finger drops the ball rather than throwing it.");
        yield return new WaitForSeconds(1.5f);
        Assert.AreEqual(TableTop.y + 0.109f, ball.transform.position.y, 0.02f, "The ball lands on the table top.");
        Assert.Less(Vector3.Distance(Flat(ball.transform.position), Flat(TableTop)), 0.3f);
    }

    [UnityTest] public IEnumerator FlickRollsTheBallIntoThePin()
    {
        var pin = Pin(game.playArea.transform, new Vector3(0, 0, 2.4f));
        var ball = Ball(game.playArea.transform);
        yield return new WaitForSeconds(0.5f);
        Assert.Less(Vector3.Angle(pin.transform.up, Vector3.up), 2f, "The pin stands still before it is hit.");

        Assert.IsTrue(hand.TryGrab(Screen(ball.transform.position)));
        yield return Carry(Vector3.zero, new Vector3(0, 0, 0.8f), 0.25f);
        Assert.IsTrue(hand.Release(), "Letting go mid-swipe rolls the ball.");
        Assert.Greater(ball.Body.linearVelocity.z, 1.5f);
        yield return new WaitForSeconds(3f);
        Assert.Greater(Vector3.Angle(pin.transform.up, Vector3.up), 45f, "The pin is knocked over.");
    }

    [UnityTest] public IEnumerator AGlancingHitLeavesThePinAtRest()
    {
        // A ball 12 cm off-centre clips the pin. With a Capsule Collider the pin balanced at about 45 degrees
        // and spun like a top for over 8 s; the convex pin collider falls and stops.
        var pin = Pin(game.playArea.transform, new Vector3(0, 0, 2.4f));
        var ball = Ball(game.playArea.transform, 0.12f);
        yield return new WaitForSeconds(0.5f);
        Assert.IsTrue(hand.TryGrab(Screen(ball.transform.position)));
        yield return Carry(new Vector3(0.12f, 0, 0), new Vector3(0.12f, 0, 0.8f), 0.25f);
        Assert.IsTrue(hand.Release());
        yield return new WaitForSeconds(4f);
        float tilt = Vector3.Angle(pin.transform.up, Vector3.up);
        Assert.IsTrue(tilt < 5f || tilt > 80f, $"The pin is standing or lying down, not balanced part-way (tilt {tilt:0}°).");
        Assert.Less(pin.Body.angularVelocity.magnitude, 1f, "The pin has stopped spinning.");
    }

    [UnityTest] public IEnumerator FallenAndMovedObjectsGoBackToTheirStart()
    {
        var ball = Ball(game.playArea.transform);
        yield return new WaitForFixedUpdate();
        ball.Body.position = new Vector3(0, -5f, 0);
        yield return new WaitForFixedUpdate(); yield return new WaitForFixedUpdate();
        Assert.Greater(ball.Body.position.y, 0f, "Anything that falls through the world is put back.");

        ball.Body.position = new Vector3(1f, 0.109f, 1f);
        yield return new WaitForFixedUpdate();
        game.playArea.ResetObjects();
        Assert.Less(Vector3.Distance(ball.transform.position, new Vector3(0, 0.109f, 0)), 0.001f);
    }

    IEnumerator Carry(Vector3 from, Vector3 to, float seconds)
    {
        for (float t = 0; t < seconds; t += Time.deltaTime)
        {
            hand.Drag(Screen(Vector3.Lerp(from, to, t / seconds)));
            yield return null;
        }
        hand.Drag(Screen(to));
        yield return null;
    }

    Vector2 Screen(Vector3 world) => view.WorldToScreenPoint(world);
    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0, v.z);

    /// <summary>The same steps as Activity 2: the supplied model, its collider, a Rigidbody with real mass, and a Grabbable.</summary>
    static Grabbable Ball(Transform parent, float x = 0f)
    {
        var ball = Model("Bowling Ball", parent, new Vector3(x, 0.109f, 0));
        ball.AddComponent<SphereCollider>();
        Body(ball, 7f);
        var grabbable = ball.AddComponent<Grabbable>();
        grabbable.keepUpright = false;
        return grabbable;
    }

    static Grabbable Pin(Transform parent, Vector3 position)
    {
        var pin = Model("Bowling Pin", parent, position);
        var hull = pin.AddComponent<MeshCollider>();
#if UNITY_EDITOR
        hull.sharedMesh = UnityEditor.AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Models/Bowling pin collider.asset");
#endif
        hull.convex = true;
        Body(pin, 1.5f);
        return pin.AddComponent<Grabbable>();
    }

    static GameObject Model(string name, Transform parent, Vector3 position)
    {
#if UNITY_EDITOR
        var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Models/{name}.prefab");
        var model = Object.Instantiate(prefab, parent);
        model.name = name;
        model.transform.localPosition = position;
        return model;
#else
        throw new System.NotSupportedException("These tests load the models from the Editor's asset database.");
#endif
    }

    static void Body(GameObject target, float mass)
    {
        var body = target.AddComponent<Rigidbody>();
        body.mass = mass;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }
}
