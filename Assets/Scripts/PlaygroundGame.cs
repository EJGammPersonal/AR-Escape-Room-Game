using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace PhysicsPlayground
{
    /// <summary>
    /// Week 6 template. Tap the floor to place the Play Area, then carry, drop and roll anything under it
    /// that has a Rigidbody, a collider and a Grabbable. On a phone, detected planes have colliders, so
    /// objects land on real tables and bounce off real walls. In the Editor a virtual room stands in.
    /// </summary>
    public sealed class PlaygroundGame : MonoBehaviour
    {
        public ARSession session;
        public GameObject xrOrigin;
        public Camera arCamera;
        public ARPlaneManager planes;
        public ARRaycastManager raycasts;
        public ARAnchorManager anchors;
        public PlayArea playArea;
        public GrabInteractor interactor;
        public ActivateScript activateScript;
        public Deactivatescript deactivatescript;
        public Material practiceMat;
        public float cooldownAfterActivate = 0.5f;
        public Transform PrismCamera;
        public Transform PrisonCamera;
        public bool PrismCam;
        public bool PrisonCam;
        

        /// <summary>A floor plane must be at least this far below the phone, so a table is not mistaken for it.</summary>
        const float FloorBelowCamera = 0.7f;

        readonly List<ARRaycastHit> planeHits = new List<ARRaycastHit>();
        PlaygroundUI ui;
        ARAnchor anchor;
        bool editorMode, arRunning, started, placed, pointerWasDown, menuOpen, escaped;
        float practiceYaw, practicePitch, messageUntil;
        string message = "";
        GUIStyle escapeTitleStyle, playAgainStyle;

        public bool Placed => placed;
        public bool Started => started;

        void Start()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            editorMode = Application.isEditor || Application.platform != RuntimePlatform.Android;
            playArea.gameObject.SetActive(false);
            ui = gameObject.AddComponent<PlaygroundUI>();
            ui.Create(Primary, Secondary, TogglePlanes);
            if (editorMode) SetupPracticeRoom();
            interactor.view = arCamera;
            ShowIntro();
        }

        // ---------------------------------------------------------------- Buttons

        void Primary()
        {
            if (!started) { if (editorMode) BeginPlaying(); else StartCoroutine(StartAR()); }
            else if (placed && !menuOpen) menuOpen = true;
            else if (placed)
            {
                menuOpen = false;
                interactor.Cancel(); playArea.ResetObjects(); Say("Everything is back where it started.");
            }
        }

        void Secondary()
        {
            if (!placed || !menuOpen) return;
            menuOpen = false;
            interactor.Cancel();
            playArea.ResetObjects();
            playArea.gameObject.SetActive(false);
            if (anchor != null) anchors.TryRemoveAnchor(anchor);
            anchor = null; placed = false;
            Say("Tap the floor to place the play area again.");
        }

        void TogglePlanes()
        {
            if (menuOpen) { menuOpen = false; return; }
            PlaneVisual.Visible = !PlaneVisual.Visible;
            Say(PlaneVisual.Visible ? "Planes shown." : "Planes hidden. Their colliders are still there.");
        }

        /// <summary>Replaces the game controls with the escape screen.</summary>
        public void YouEscaped()
        {
            escaped = true;
            menuOpen = false;
            interactor.Cancel();
        }

        void OnGUI()
        {
            if (!escaped) return;

            float width = Mathf.Min(Screen.width * 0.86f, 620f);
            float height = Mathf.Min(Screen.height * 0.82f, 560f);
            var panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            var oldColor = GUI.color;
            GUI.color = new Color(0.20f, 0.23f, 0.27f);
            GUI.Box(panel, GUIContent.none);
            GUI.color = oldColor;

            escapeTitleStyle ??= new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp((int)(width * 0.075f), 24, 48),
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            playAgainStyle ??= new GUIStyle(GUI.skin.button)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp((int)(width * 0.055f), 20, 36),
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white },
                hover = { textColor = Color.white },
                active = { textColor = Color.white }
            };

            float titleHeight = height * 0.23f;
            var title = new Rect(panel.x + width * 0.08f, panel.y + height * 0.16f, width * 0.84f, titleHeight);
            GUI.color = new Color(1f, 0.43f, 0.12f);
            GUI.Box(title, GUIContent.none);
            GUI.color = oldColor;
            GUI.Label(title, "You(s) Escaped!", escapeTitleStyle);

            var button = new Rect(panel.x + width * 0.18f, panel.y + height * 0.62f, width * 0.64f, height * 0.16f);
            GUI.color = new Color(1f, 0.43f, 0.12f);
            bool playAgain = GUI.Button(button, "Play Again?", playAgainStyle);
            GUI.color = oldColor;
            if (playAgain) ResetWholeGame();
        }

        void ResetWholeGame()
        {
            interactor.Cancel();
            playArea.ResetObjects();
            playArea.gameObject.SetActive(false);
            if (anchor != null) anchors.TryRemoveAnchor(anchor);
            anchor = null;
            placed = started = menuOpen = escaped = pointerWasDown = false;
            if (arRunning)
            {
                session.gameObject.SetActive(false);
                xrOrigin.SetActive(false);
                arRunning = false;
            }
            ShowIntro();
        }

        // ---------------------------------------------------------------- Starting

        void ShowIntro()
        {
            ui.ShowCard("Escape From Captivity",
                "You are the same person from two different realities, one in Prison" +
                "and the other in Prism.\n\n" +
                (editorMode ? "W A S D to walk, hold the right mouse button to look, and the left " +
                              "mouse button is your finger.\n\n" : "") +
                "By Opening a Portal, You both now have a chance to escape using the resources you each have," +
                "however some objects have been scattered");
        }

        IEnumerator StartAR()
        {
            ui.HideCard();
            Say("Starting AR…");
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera))
            {
                bool answered = false;
                var callbacks = new UnityEngine.Android.PermissionCallbacks();
                callbacks.PermissionGranted += _ => answered = true;
                callbacks.PermissionDenied += _ => answered = true;
                UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Camera, callbacks);
                float timeout = Time.realtimeSinceStartup + 60;
                while (!answered && Time.realtimeSinceStartup < timeout) yield return null;
                if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera))
                {
                    ShowIntro(); Say("Camera permission is needed. Enable it in Android Settings, then retry.");
                    yield break;
                }
            }
#endif
            if (ARSession.state == ARSessionState.None || ARSession.state == ARSessionState.CheckingAvailability)
                yield return ARSession.CheckAvailability();
            if (ARSession.state == ARSessionState.NeedsInstall) yield return ARSession.Install();
            if (ARSession.state == ARSessionState.Unsupported || ARSession.state == ARSessionState.NeedsInstall)
            {
                ShowIntro(); Say("AR is unavailable. Update Google Play Services for AR and check the device.");
                yield break;
            }
            session.gameObject.SetActive(true);
            session.enabled = true;
            xrOrigin.SetActive(true);
            arRunning = true;
            BeginPlaying();
        }

        /// <summary>Closes the instruction card. Public so tests can start without pressing the button.</summary>
        public void BeginPlaying()
        {
            ui.HideCard();
            started = true;
        }

        /// <summary>Puts the Play Area at a floor pose, facing away from the camera, with everything at its start.</summary>
        public void PlaceAt(Pose pose)
        {
            Vector3 forward = Vector3.ProjectOnPlane(arCamera.transform.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            var rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
            playArea.transform.SetPositionAndRotation(pose.position, rotation);
            playArea.gameObject.SetActive(true);
            if (playArea.floorShadow != null) playArea.floorShadow.enabled = !editorMode;
            playArea.ResetObjects();
            placed = true;
            int count = playArea.Objects.Length;
            Say(count == 0 ? "Placed, but the play area is empty. Add a ball and a pin under Play Area." :
                "The fabric of reality has been torn, begin");
        }

        bool TryPlace(Vector2 screenPoint)
        {
            if (editorMode)
            {
                if (!Physics.Raycast(arCamera.ScreenPointToRay(screenPoint), out var hit, 15f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return false;
                var surface = hit.collider.GetComponent<PlaySurface>();
                if (surface == null || !surface.floor) return false;
                PlaceAt(new Pose(hit.point, Quaternion.identity));
              //  deactivatescript.Deactivate();
                return true;
            }
            if (!raycasts.Raycast(screenPoint, planeHits, TrackableType.PlaneWithinPolygon)) return false;
            float floorLimit = arCamera.transform.position.y - FloorBelowCamera;
            foreach (var hit in planeHits)
            {
                var plane = planes.GetPlane(hit.trackableId);
                if (plane == null || plane.alignment != PlaneAlignment.HorizontalUp || hit.pose.position.y > floorLimit) continue;
                PlaceAt(hit.pose);
                anchor = anchors.AttachAnchor(plane, new Pose(hit.pose.position, playArea.transform.rotation));
               // deactivatescript.Deactivate();
                return true;
            }
            return false;
        }

        // ---------------------------------------------------------------- Frame update

        void Update()
        {
            if (escaped) return;
            if (editorMode && started) MovePracticeCamera();
            FollowAnchor();
            bool tracking = TrackingOK(out string trackingAdvice);
            if (started && tracking) HandlePointer();
            else if (interactor.Held != null) interactor.Cancel();
            Render(trackingAdvice);
        }

        void HandlePointer()
        {
            bool down = PointerDown(out Vector2 point);
            if (down && !pointerWasDown && !PlaygroundUI.IsPointerOverUI(point))
            {
                if (placed) interactor.TryGrab(point);
                //if (placed) interactor.TryActivateToggle(point);
                else if (!TryPlace(point))
                    Say(editorMode ? "Click on an Open Area" : "No floor there yet. Give the Camera time to Detect it");
            }
            else if (down && interactor.Held != null) interactor.Drag(point);
            else if (!down && pointerWasDown && interactor.Held != null)
            {
                string name = interactor.Held.name;
                float speed = Mathf.Min(interactor.FingerSpeed, interactor.Held.maxThrowSpeed);
                Say(interactor.Release() ? $"Released {name} at {speed:0.0} m/s." : $"Dropped {name}.");
            }
            pointerWasDown = down;

            bool click = PointerClicked(out Vector2 clickPoint);
            if (click && placed) interactor.TryActivateToggle(clickPoint);
        }
        
        void FollowAnchor()
        {
            // Anchors are refined as ARCore learns the room. Only follow real corrections: moving the
            // parent of a Rigidbody teleports it, which would wake every pin on each tiny update.
            if (anchor == null || anchor.trackingState != TrackingState.Tracking) return;
            var root = playArea.transform;
            if (Vector3.Distance(root.position, anchor.transform.position) > 0.01f ||
                Quaternion.Angle(root.rotation, anchor.transform.rotation) > 1f)
                root.SetPositionAndRotation(anchor.transform.position, anchor.transform.rotation);
        }

        bool TrackingOK(out string advice)
        {
            advice = null;
            if (editorMode || !arRunning) return true;
            if (ARSession.state == ARSessionState.SessionTracking) return true;
            advice = ARSession.notTrackingReason switch
            {
                NotTrackingReason.ExcessiveMotion => "Moving too fast. Stop, then turn slowly.",
                NotTrackingReason.InsufficientLight => "Too dark to track. Move towards better light.",
                NotTrackingReason.InsufficientFeatures => "Point at a textured area, not a blank wall or floor.",
                NotTrackingReason.Relocalizing => "Relocating. Point back towards where you started.",
                _ => "Tracking is starting. Move the device slowly."
            };
            return false;
        }

        void Render(string warning)
        {
            if (escaped) return;
            if (!started) { ui.Buttons("Open Rift", null, null); ui.Status("", null); return; }
            ui.Buttons(placed ? menuOpen ? "Restart" : "Menu" : null,
                placed && menuOpen ? "Move Area" : null,
                placed && menuOpen ? "Back" : !editorMode ? PlaneVisual.Visible ? "Hide planes" : "Show planes" : null);
            string line = Time.time < messageUntil ? message : Hint();
            ui.Status(line, warning);
        }

        string Hint()
        {
            if (!placed) return editorMode ? "Some Objects are more useful to the other you than yourself!" :
                "Try experimenting with foreign resources";
            if (playArea.Objects.Length == 0) return "The Area is Empty";
            if (interactor.Held != null) return $"Carrying {interactor.Held.name}. Release the object by lifting your Finger.";
            var spot = playArea.pinSpot != null ? playArea.pinSpot.position : playArea.transform.position;
            Vector3 offset = Vector3.ProjectOnPlane(spot - arCamera.transform.position, Vector3.up);
            return $"Take You time to Plan your escape...";
        }

        void Say(string value) { message = value; messageUntil = Time.time + 3f; }

        // ---------------------------------------------------------------- Input

        static bool PointerDown(out Vector2 point)
        {
            point = default;
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                point = Touchscreen.current.primaryTouch.position.ReadValue();
                return true;
            }
            if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            {
                point = Mouse.current.position.ReadValue();
                return true;
            }
            return false;
        }

        static bool PointerClicked(out Vector2 point)
        {
            point = default;
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.tap.isPressed)
            {
                point = Touchscreen.current.primaryTouch.position.ReadValue();
                return true;
            }
            if (Mouse.current != null && Mouse.current.leftButton.isPressed)
            {
                point = Mouse.current.position.ReadValue();
                return true;
            }
            return false;
        }

        // ---------------------------------------------------------------- Editor practice room

         void SetupPracticeRoom()
         {
            xrOrigin.SetActive(false);
            session.gameObject.SetActive(false);
             var cameraObject = new GameObject("Practice camera", typeof(Camera), typeof(AudioListener));
             arCamera = cameraObject.GetComponent<Camera>();
             arCamera.tag = "MainCamera";
             arCamera.clearFlags = CameraClearFlags.SolidColor;
             arCamera.backgroundColor = new Color(0.05f, 0.08f, 0.11f);
             arCamera.nearClipPlane = 0.02f; arCamera.farClipPlane = 30f; arCamera.fieldOfView = 62f;
             cameraObject.transform.position = new Vector3(0, 1.4f, -1.4f);
        //     practicePitch = 30f;
             cameraObject.transform.rotation = Quaternion.Euler(practicePitch, 0, 0);
             var room = new GameObject("Practice room").transform;
        //     var wall = new Color(0.52f, 0.56f, 0.6f);
             Block(room, "floor", true, new Vector3(0, -0.05f, 1.5f), new Vector3(6, 0.1f, 8), new Color(0.32f, 0.36f, 0.4f));
        //     Block(room, "wall", false, new Vector3(0, 1.4f, 5.5f), new Vector3(6, 2.8f, 0.1f), wall);
        //     Block(room, "wall", false, new Vector3(0, 1.4f, -2.5f), new Vector3(6, 2.8f, 0.1f), wall);
        //     Block(room, "wall", false, new Vector3(-3f, 1.4f, 1.5f), new Vector3(0.1f, 2.8f, 8), wall * 0.92f);
        //     Block(room, "wall", false, new Vector3(3f, 1.4f, 1.5f), new Vector3(0.1f, 2.8f, 8), wall * 0.92f);
        //     Block(room, "table", false, new Vector3(-1.7f, 0.72f, 1.2f), new Vector3(1.4f, 0.06f, 0.8f), new Color(0.55f, 0.4f, 0.27f));
        //     Block(room, "table base", false, new Vector3(-1.7f, 0.35f, 1.2f), new Vector3(1.3f, 0.68f, 0.7f), new Color(0.3f, 0.32f, 0.36f));
        //     Block(room, "box", false, new Vector3(1.8f, 0.2f, 2.2f), new Vector3(0.6f, 0.4f, 0.6f), new Color(0.38f, 0.28f, 0.22f));
         }

        void Block(Transform parent, string kind, bool floor, Vector3 position, Vector3 size, Color colour)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "Practice " + kind;
            block.transform.SetParent(parent, false);
            block.transform.localPosition = position; block.transform.localScale = size;
            block.AddComponent<PlaySurface>().floor = floor;
            var renderer = block.GetComponent<Renderer>();
            renderer.sharedMaterial = practiceMat;
            var tint = new MaterialPropertyBlock();
            tint.SetColor("_Color", colour);
            renderer.SetPropertyBlock(tint);
        }

        void MovePracticeCamera()
        {
            var view = arCamera.transform;
            if (Mouse.current != null && Mouse.current.rightButton.isPressed)
            {
                Vector2 delta = Mouse.current.delta.ReadValue() * 0.15f;
                practiceYaw += delta.x;
                practicePitch = Mathf.Clamp(practicePitch - delta.y, -70f, 80f);
                view.rotation = Quaternion.Euler(practicePitch, practiceYaw, 0);
            }
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            Vector3 forward = Vector3.ProjectOnPlane(view.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(view.right, Vector3.up).normalized;
            Vector3 move = Vector3.zero;
            if (keyboard.wKey.isPressed) move += forward;
            if (keyboard.sKey.isPressed) move -= forward;
            if (keyboard.dKey.isPressed) move += right;
            if (keyboard.aKey.isPressed) move -= right;
            float speed = keyboard.leftShiftKey.isPressed ? 2.2f : 1.1f; // Brisk and fast walking speeds, in m/s.
            Vector3 next = view.position + move.normalized * speed * Time.deltaTime;
            next.x = Mathf.Clamp(next.x, -2.7f, 2.7f); next.z = Mathf.Clamp(next.z, -2.2f, 5.2f);
            view.position = next;

            if (keyboard.spaceKey.isPressed)
            {
                if(PrismCam == true)
                {
                    arCamera.transform.position = PrisonCamera.position;
                    arCamera.transform.rotation = PrisonCamera.transform.rotation;
                    PrismCam = false;
                    PrisonCam = true;
                }
                else if(PrisonCam == true)
                {
                    arCamera.transform.position = PrismCamera.transform.position;
                    arCamera.transform.rotation = PrismCamera.transform.rotation;
                    PrisonCam = false;
                    PrismCam = true;
                }
            }
        }

        void OnDestroy()
        {
            Screen.sleepTimeout = SleepTimeout.SystemSetting;
            PlaneVisual.Visible = true;
        }
    }
}
