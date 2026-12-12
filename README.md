# Physics Playground: Week 6 student template

Open this individual folder in Unity Hub with Unity 6000.3.17f1, then open
Assets/Scenes/PhysicsPlayground.unity. AR Foundation and ARCore are pinned to 6.3.5.

The scene is already set up: AR session, plane detection with a collider on every
detected plane, and a Play Area that is placed where you tap the floor. Anything under
Play Area with a Rigidbody, a collider and a Grabbable component can be picked up,
put down on a surface, and rolled or thrown by letting go while your finger is moving.

The Play Area is empty. Add the ball and the pin by following Activity 2 on the Week 6
In-Session Canvas page. Visual-only models are in Assets/Models:
- Bowling Ball: 21.8 cm across, pivot at its centre. Position (0, 0.109, 0).
- Bowling Pin: 38.1 cm tall, pivot at its base. Position (0, 0, 2.4).
- Bowling pin collider: a simplified pin mesh for a convex Mesh Collider.
1 unit = 1 metre. Use real masses: about 7 kg for the ball and 1.5 kg for a pin.

Press Play and choose Start for Editor practice: a virtual room where W A S D walks,
the right mouse button looks around, and the left mouse button is your finger.
Editor practice does not test tracking, planes or walking.

To test on a device, connect it by USB and use File > Build Profiles > Android > Build And Run.
The Android settings are already saved in the project. Clear about 2 m x 4 m of floor,
keep away from stairs and doors, and look up from the screen when you walk.

Window > General > Test Runner runs the included tests. They check the template and
carry, drop and roll a ball and pin made in code; they do not need your objects.
Week 6 > Create or repair template scene rebuilds the scene and replaces your edits to it.
Keep scene changes outside Play mode, and back up Assets, Packages and ProjectSettings.
