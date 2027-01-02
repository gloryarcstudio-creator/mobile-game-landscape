// Camera like the prototype's: it orbits a ground point (tx, tz) at a distance, pitch and yaw
// (applyCam() in landscape.html), with the same limits. Touch (Glory's design from version 74): one finger pans
// in camera mode, two fingers pan and pinch to zoom, no twist; the arrow buttons turn the camera (Spin).
// Since U4 the ground holds on to the finger like in the prototype (groundAt on the plane y = 1.2): the spot
// under the finger stays under it while panning, and pinching or the mouse wheel zooms around the fingers or
// the cursor. Mouse: left drag pans, right drag turns (and tilts), wheel zooms.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class CameraRig : MonoBehaviour
    {
        public float tx = 17.45f, tz = 13.95f, yaw = YAW, pitch = .72f, dist = 35f;
        // step U907 (Core/Tilt): wish: how the player tilts the view; pitch is never lower than what stands around the camera allows (need)
        bool Tilts => View != null && View.Land.ArtRevision >= 455; float wish = .72f, shown = .72f, need, leanTo = -1; readonly Tilt tilt = new Tilt();
        public bool Low => (leanTo >= 0 ? leanTo : wish) < .56f;
        public void Lean(bool low) { leanTo = low ? (float)Tilt.LOW : (float)Tilt.USUAL; Moves++; }                    // glides there
        public void Above() { pitch = wish = .72f; need = 0; leanTo = -1; level = PLANE; }                              // at once
        void Lie()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f); if (leanTo >= 0) { wish += (leanTo - wish) * (1 - Mathf.Exp(-5 * dt)); if (Mathf.Abs(leanTo - wish) < .004f) { wish = leanTo; leanTo = -1; } }
            float low = Mathf.Max(wish, (float)Tilt.Least(dist, cam.fieldOfView * .5f * Mathf.Deg2Rad)), was = level;
            // from above the camera looks at a point of one plane, under the hills; a low view turns round the ground that is seen in the middle of the picture. While a finger holds the map its plane stays
            float to = PLANE + (float)Tilt.Raise(low, View.Land.StandY, tx, tz, PLANE); if (level != to && !grab && (!two || tilt.On)) { level += (to - level) * (1 - Mathf.Exp(-4 * dt)); if (Mathf.Abs(to - level) < .003f) level = to; Slide(level - was); }
            if (low >= Tilt.USUAL) { need = 0; return; }
            float must = (float)Tilt.Clear(View.Over, tx, level, tz, yaw, dist, low); need = Mathf.Max(need, low); need = must > need ? Mathf.Min(must, need + dt * .9f) : Mathf.Max(must, need - dt * .25f);
        }
        float level = PLANE;                                                                                           // the height of the point it looks at
        void Slide(float up) { float d = up / Mathf.Tan(pitch); tx += d * Mathf.Sin(yaw); tz += d * Mathf.Cos(yaw); }      // the same place stays in the middle
        public Vector2 Flat { get { float d = (level - PLANE) / Mathf.Tan(pitch); return new Vector2(tx - d * Mathf.Sin(yaw), tz - d * Mathf.Cos(yaw)); } }      // where the view meets the plane, as FlyTo with plain takes it
        public bool PanEnabled = true;   // off while a land tool uses the single finger
        public float Spin;               // -1, 0 or 1 while an arrow button is held (cam.yaw += spin*dt*1.6)
        public const float YAW = .19f; const float AFAR = 18; bool flying, flyStraight; float flyX, flyZ, flyDist;   // camFly: an easy glide to a place, stopped by any touch

        // flyTo(x, z, dist)
        public void Stay() { flying = false; fling.Stop(); }
        public float Least = 9;      // step U1278: how near one may come; nearer while one looks for the children
        public bool Hush;      // step U1278: no signs over the map while one plays on it
        public void FlyTo(float x, float z, float d, bool plain = false, bool straight = false) { if (Walk != null) WalkEnd(); if (Tilts && (straight || Low && (x - tx) * (x - tx) + (z - tz) * (z - tz) > AFAR * AFAR)) leanTo = (float)Tilt.USUAL; flyStraight = straight; Moves++; fling.Stop(); flying = true; flyX = x; flyZ = z; flyUp = plain ? 0 : High(x, z); flyDist = d; Follow = null; }
        // the same at once, for the rehearsal: without the glide from a walk or to a place
        public void Cut() { Stay(); if (Walk != null) WalkEnd(); blend = 1; }
        public void At(float x, float z, float d) { Cut(); dist = d; var to = Behind(x, z, High(x, z), d); tx = to.x; tz = to.y; Apply(); }
        // step U1086 (Core/Framing.Home): the game goes on: the village is in the part of the screen the cards leave free, to the right of the middle and below it
        public void Homeward()
        {
            if (View == null || View.Land.ArtRevision < 455 || !View.Loaded || !TerraMir.Core.Framing.Home(View.Sites.List, View.StartBuildings, out double x, out double z, out double d)) return;
            Spot = new Vector2(.10f, -.10f); At((float)x, (float)z, (float)d); Spot = Vector2.zero;
        }
        // step U718: the camera looks at a point of the plane y = 1.2, so what stands on a hill was brought to the upper edge of the screen, under the messages;
        // in the campaign the point it looks at is the one behind which the place itself is seen
        const float PLANE = 1.2f; float flyUp;
        float High(float x, float z) => View == null || View.Land.ArtRevision < 455 ? 0 : (float)System.Math.Max(View.Land.StandY(x, z), TerraMir.Core.LandShape.WATER) - PLANE;
        public Vector2 Spot; public bool Flying => flying;                 // step U872: where on the screen that place is to be seen, from −1 to 1; zero is the middle
        public int Moves { get; private set; }                             // how many times the view was sent somewhere, by the player or by the game
        const float OVER = 14; float Slack => Spot == Vector2.zero ? 0 : OVER; float slack;      // so far over the map's edge it may look then, for a house on the shore; afterwards it stays there until it is moved
        Vector2 Behind(float x, float z, float up, float d)
        {
            up -= level - PLANE; if (up == 0 && Spot == Vector2.zero) return new Vector2(x, z);
            TerraMir.Core.Framing.Ground(Spot.x, Spot.y, d, pitch, Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad), (float)Screen.width / Mathf.Max(1, Screen.height), up, out double side, out double near);
            float back = (float)near, r = (float)side, s = Mathf.Sin(yaw), c = Mathf.Cos(yaw); return new Vector2(Mathf.Clamp(x - back * s - r * c, 1 - Slack, View.Land.W - 1 + Slack), Mathf.Clamp(z - back * c + r * s, 1 - Slack, View.Land.H - 1 + Slack));
        }
        // followF, followD: the resident the camera goes with, and how near it comes first (step U645); a pan lets go
        public object Follow { get; private set; } System.Func<Vector2> followAt;   // step U716: or a child
        float followD; Vector2 grabAt;
        public void FollowOn(TerraMir.Core.Folk.Person f) => FollowOn(f, f == null ? null : () => new Vector2((float)f.X, (float)f.Z));
        public void FollowOn(object who, System.Func<Vector2> at) { Follow = who; followAt = at; followD = who == null ? 0 : Mathf.Min(dist, 15); if (who != null) { Moves++; flying = false; fling.Stop(); } }
        // step U688: the map goes on after the finger; TAP: a finger that has moved less has only tapped
        readonly TerraMir.Core.Fling fling = new TerraMir.Core.Fling();
        static float Tap => 10 * Mathf.Max(1, Screen.dpi / 160f);
        public bool Rolling => fling.On && fling.Speed > dist * .12f;      // fast enough that a touch is meant to stop it
        void Let(Vector2 at)
        {
            if (grab && PanEnabled && (at - grabAt).magnitude > Tap) fling.Let(dist * .04, dist * 1.5); else fling.Stop();
            grab = false;
        }
        // step U875 (Core/Stroll): a walk beside a resident, low behind them. walkAt: where their feet are, in the world's coordinates, and which way they face; blend: from the view there was to the new one, both ways
        public Stroll Walk { get; private set; } System.Action<double[]> walkAt; readonly double[] feet = new double[4], eye = new double[3], look = new double[3]; Vector3 blendAt; Quaternion blendTurn; float blend = 1, blendAngle; bool strolls; Vector2 stroll;
        public float WalkK { get; private set; }                            // how far the view is that of a walk, 0 to 1 (EveningView: the haze)
        const float WALK_ANGLE = 46, WALK_FAR = 95, BLEND = 1.3f, LEAPS = 9; float blendFor = BLEND, arch; bool onward;      // onward: from one companion to another, not from the usual view
        void Blend() { blend = 0; blendFor = BLEND; arch = 0; onward = false; blendAt = transform.position; blendTurn = transform.rotation; blendAngle = cam.fieldOfView; }
        // with: null for a resident, or what the walk is with (step U877); who is far away is reached in an arch over the land
        public void WalkWith(System.Action<double[]> at, System.Func<double, double, double, double, double, double, double, double> open, Company with = null)
        {
            walkAt = at; at(feet); double from = with == null ? double.NaN : with.From(Walk == null ? yaw : Walk.Yaw), far = Walk == null ? 0 : System.Math.Sqrt((feet[0] - Walk.X) * (feet[0] - Walk.X) + (feet[2] - Walk.Z) * (feet[2] - Walk.Z)); bool first = Walk == null, over = !first && far < LEAPS;
            Moves++; Stay(); Follow = null; strolls = false; two = grab = false; if (first) { Walk = new Stroll { Open = open, Barred = View.Barred, Ground = View.Floor }; } Walk.Open = open; bool room = with != null && with.Room > 0; Walk.Barred = !room ? View.Barred : with.Barred ?? ((x, y, z, ux, uz) => false); Walk.Down = room && !with.Tower; Walk.Swing = with != null ? with.Swing : 0; if (with != null && !double.IsNaN(with.Turn)) Walk.Front = with.Turn; Walk.Aside = with != null ? with.Aside : Stroll.ASIDE; if (room && with.Hides != null) Walk.Hidden = with.Hides; else if (Draws.Around != null) Walk.Hidden = Draws.Around.Hide; Walk.Ahead = with != null && with.High ? 0 : 1; Walk.Bower = with != null && with.Perched; if (with != null) Walk.Fit(0, with.Dist, with.Pitch, with.Lowest, 12); else if (first || walkWith != null) Walk.Fit(); walkWith = with; fitted = with != null ? with.Dist : 0;
            if (over) { blend = 1; Walk.Over(feet[0], feet[2], feet[3], from); return; }
            Blend(); if (!first) { onward = true; arch = Mathf.Min(16, (float)far * .3f); blendFor = Mathf.Min(2.6f, BLEND + (float)far * .03f); } Walk.Begin(feet[0], feet[1], feet[2], feet[3], from);
        }
        Company walkWith; double fitted;      // step U1178: the distance the walk was set for: the animal may turn out to be larger
        // how far the companion is, 0: no walk; step U894: then leaves keep out of the lens as well (Shaders/Foliage)
        // step U909: and no leaves hide the companion: those on the way to them, within SIGHT of a resident's middle, are sifted out
        static readonly int LeafLens = Shader.PropertyToID("_LeafLens"), LeafSight = Shader.PropertyToID("_LeafSight"), LeafLow = Shader.PropertyToID("_LeafLow"); const float SIGHT = .46f;
        void Beside(float far)
        {
            if (far <= 0 && Draws.Beside <= 0) return; Draws.Beside = far; Shader.SetGlobalFloat(LeafLens, walkWith == null ? Mathf.Min(.8f, far * .45f) : Mathf.Clamp(far * .8f, 0, 1.6f));      // step U916: beside an animal the camera stands low among the twigs of a spruce, two steps from it: nothing of them is left up to there
            var mid = far > 0 ? LandView.ToWorld(Walk.X, Walk.Y - (walkWith == null ? Stroll.WAIST : 0), Walk.Z) : Vector3.zero; Shader.SetGlobalVector(LeafSight, new Vector4(mid.x, mid.y, mid.z, far > 0 ? SIGHT * (walkWith == null ? 1 : (float)(walkWith.Dist / Stroll.DIST)) : 0));
            Shader.SetGlobalFloat(LeafLow, far > 0 && walkWith != null ? (float)walkWith.Low : 0);      // step U1182
            Draws.Sight = new Vector4(mid.x, mid.y, mid.z, far > 0 && walkWith == null ? SIGHT : 0);      // step U1005: an animal is large itself, nothing of it may become a ghost
        }
        // step U1091: a post right beside the lens is drawn no more while the camera glides past it
        static readonly int PostSight = Shader.PropertyToID("_PostSight"); bool posted; const float FLAG = .30f;
        void Posted()
        {
            var p = transform.position; double x = 0, z = 0, far = Walk == null ? 9 : View.Post(p.x, p.y, -p.z, out x, out z); float gone = (float)(1 - Evening.Sstep(.55, .92, far)); if (gone <= 0 && !posted) return;
            posted = gone > 0; Shader.SetGlobalVector(PostSight, new Vector4((float)x, -(float)z, FLAG, gone));
        }
        // step U1203: a walk that begins with the game: it is there at once; and from a walk back to a view that was kept: x, z, distance, yaw
        public void Sudden() { blend = 1; Apply(); }
        public void WalkEnd(Vector4 to) { WalkEnd(); blendFor = 2.4f; arch = 1.5f; yaw = to.w; tx = to.x; tz = to.y; dist = to.z; Apply(); }
        public void WalkEnd() { if (Walk == null) return; Blend(); Moves++; var w = Walk; Walk = null; walkAt = null; walkWith = null; yaw = (float)w.Yaw; Above(); dist = 15; var to = new Vector2((float)w.X, (float)w.Z); tx = to.x; tz = to.y; to = Behind(tx, tz, High(tx, tz), dist); tx = to.x; tz = to.y; Apply(); }
        // step U1230: through a spyglass (Runtime/LongviewPanel): the place that is looked at, from how far, how steeply, which way, and the angle of the lens
        public float[] Glass; public float Lensing;      // step U1239: with Glass: what is nearer than about a half of this goes out of the picture; 0: as from above
        public System.Action<Vector2> Scope; public bool Pressed => strolls;      // step U1218: while the player looks through the telescope the finger turns it and not the camera
        void Strolls()
        {
            float perPoint = 1.9f / Mathf.Max(1, Screen.height);
            if (Input.touchCount >= 2)
            {
                strolls = false; Touch a = Input.GetTouch(0), b = Input.GetTouch(1); float len = (b.position - a.position).magnitude; if (!two) { two = true; pinch0 = len; } else if (len > 8 && pinch0 > 8 && Scope == null) Walk.Zoom(pinch0 / len); pinch0 = len;
            }
            else if (Input.touchCount == 1)
            {
                Touch t = Input.GetTouch(0); if (t.phase == TouchPhase.Began || two && t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled) { strolls = OverUI == null || !OverUI(t.position); stroll = t.position; }
                else if (t.phase == TouchPhase.Moved && strolls) { var d = t.position - stroll; stroll = t.position; if (Scope != null) Scope(d); else Walk.Turn(-d.x * perPoint, -d.y * perPoint * .7f); } two = false;
            }
            else
            {
                two = false; Vector2 mp = Input.mousePosition; if (Input.touchSupported) strolls = false; else
                {
                    if (Input.GetMouseButtonDown(0)) { strolls = OverUI == null || !OverUI(mp); stroll = mp; } if (!Input.GetMouseButton(0)) strolls = false;
                    if (strolls && mp != stroll) { var d = mp - stroll; stroll = mp; if (Scope != null) Scope(d); else Walk.Turn(-d.x * perPoint, -d.y * perPoint * .7f); } if (Input.mouseScrollDelta.y != 0 && Scope == null) Walk.Zoom(Mathf.Exp(-Input.mouseScrollDelta.y * .12f));
                }
            }
            float dt = Mathf.Min(Time.deltaTime, .12f); if (Spin != 0) Walk.Turn(Spin * dt * 1.6f, 0); walkAt(feet); if (walkWith != null) { Walk.Lowest = walkWith.Lowest; Walk.Ahead = walkWith.High ? 0 : 1; Walk.Bower = walkWith.Perched; if (walkWith.Snug && walkWith.Dist > 1.12 * fitted || walkWith.Closes && System.Math.Abs(walkWith.Dist - fitted) > .015 * fitted) { Walk.Resize(fitted, walkWith.Dist); fitted = walkWith.Dist; } } Walk.Update(dt, feet[0], feet[1], feet[2], feet[3]); tx = (float)Walk.X; tz = (float)Walk.Z;
        }

        public LandView View;
        Camera cam;
        Vector2 lastMouse; bool mouseDown, rightDown;
        float pinch0; Vector2 mid0, a0, b0; bool two; readonly Core.Twist twist = new Core.Twist();
        bool grab; Vector2 grabG;          // pan={g}: the ground point held by the finger or the mouse
        public System.Func<Vector2, bool> OverUI;   // set by the on-screen controls: a press there does not pan

        // step U737: the game begins high over the island and comes down to it; two fingers or the wheel take over
        public static bool Arrives = true;                                      // the headless stand looks at the place at once
        const float ARRIVE = 3.4f, ABOVE = 46; float arriving; float arriveTo;
        public float Arriving => arriving / ARRIVE;                             // 1 as the game begins, 0 once the camera is there
        public void Here() { if (arriving > 0) { arriving = 0; dist = arriveTo; Apply(); } }      // the camera is there at once (Runtime/RehearsalPanel)
        public void Arrive() { if (!Arrives) return; arriving = ARRIVE; arriveTo = dist; dist += ABOVE; Apply(); }
        void Descend()
        {
            if (arriving <= 0) return; if (Input.touchCount >= 2 || Input.mouseScrollDelta.y != 0 || flying || Follow != null) { arriving = 0; return; }
            arriving = Mathf.Max(0, arriving - Mathf.Min(Time.unscaledDeltaTime, .05f)); float left = arriving / ARRIVE; dist = arriveTo + ABOVE * left * left * left;
        }

        void Awake()
        {
            cam = GetComponent<Camera>();
            cam.depthTextureMode |= DepthTextureMode.Depth;
            cam.nearClipPlane = .5f; cam.farClipPlane = 300f;
        }

        public void Apply()
        {
            int W = View != null ? View.Land.W : 70, H = View != null ? View.Land.H : 130;
            dist = Mathf.Clamp(dist, Least, 108);
            if (Slack <= 0) slack = Mathf.Min(slack, Mathf.Max(0, Mathf.Max(Mathf.Max(1 - tx, tx - W + 1), Mathf.Max(1 - tz, tz - H + 1)))); else slack = OVER;
            tx = Mathf.Clamp(tx, 1 - slack, W - 1 + slack); tz = Mathf.Clamp(tz, 1 - slack, H - 1 + slack);
            if (Tilts) { if (pitch != shown) wish = Mathf.Clamp(pitch, .25f, 1.45f); pitch = shown = Mathf.Max(wish, Mathf.Max(need, Mathf.Min((float)Tilt.USUAL, (float)Tilt.Least(dist, cam.fieldOfView * .5f * Mathf.Deg2Rad)))); } else pitch = Mathf.Clamp(pitch, .25f, 1.45f);
            if (Glass != null)
            {
                var g = Glass; tx = g[0]; tz = g[2]; dist = 14; float cy = Mathf.Cos(g[4]), sy = Mathf.Sin(g[4]); transform.position = LandView.ToWorld(g[0] - g[3] * cy * Mathf.Sin(g[5]), g[1] + g[3] * sy, g[2] - g[3] * cy * Mathf.Cos(g[5])); transform.LookAt(LandView.ToWorld(g[0], g[1], g[2]));
                cam.fieldOfView = g[6]; cam.nearClipPlane = g[3] - g[7]; cam.farClipPlane = WALK_FAR + g[3]; Beside(Walk != null ? Lensing : 0); IslandQuality.Reach(14, .5f, 32 * Mathf.Deg2Rad, (float)Screen.width / Mathf.Max(1, Screen.height)); return;
            }
            if (Walk != null)
            {
                dist = Mathf.Min(dist, 14); Walk.Pose(eye, look); transform.position = LandView.ToWorld(eye[0], eye[1], eye[2]); transform.LookAt(LandView.ToWorld(look[0], look[1], look[2]));
                cam.fieldOfView = WALK_ANGLE; cam.nearClipPlane = Mathf.Clamp((float)Walk.Dist * .25f, .08f, .2f); Beside((float)Walk.Dist); cam.farClipPlane = WALK_FAR; IslandQuality.Reach(14, .5f, 32 * Mathf.Deg2Rad, (float)Screen.width / Mathf.Max(1, Screen.height)); Mix(); Posted(); return;
            }
            float cp = Mathf.Cos(pitch), sp = Mathf.Sin(pitch);
            transform.position = LandView.ToWorld(tx + dist * cp * Mathf.Sin(yaw), level + dist * sp, tz + dist * cp * Mathf.Cos(yaw));
            transform.LookAt(LandView.ToWorld(tx, level, tz));
            cam.fieldOfView = Screen.width < Screen.height ? 44 : 32; IslandQuality.Reach(dist, pitch, cam.fieldOfView * Mathf.Deg2Rad, (float)Screen.width / Mathf.Max(1, Screen.height));
            if (blend < 1) Mix(); else if (cam.nearClipPlane < .5f) { cam.nearClipPlane = .5f; cam.farClipPlane = 300; } Beside(0); Posted();
        }
        // step U1204: between two ways of looking that are both level the sea's edge leaned over; the same direction, but upright
        static Quaternion Level(Quaternion q) { var way = q * Vector3.forward; return way.x * way.x + way.z * way.z < .01f ? q : Quaternion.LookRotation(way, Vector3.up); }
        void Mix() { if (blend >= 1) return; float e = blend * blend * (3 - 2 * blend); transform.position = Vector3.Lerp(blendAt, transform.position, e) + Vector3.up * (arch * 4 * e * (1 - e)); transform.rotation = Level(Quaternion.Slerp(blendTurn, transform.rotation, e)); cam.fieldOfView = Mathf.Lerp(blendAngle, cam.fieldOfView, e); }

        // groundAt(sx,sy): where the ray under a screen point meets the plane y = 1.2 (or the height of the ground, step U907), in prototype coordinates
        public bool GroundAt(Vector2 screen, out Vector2 g)
        {
            g = default;
            var r = cam.ScreenPointToRay(screen);
            if (r.direction.y > -1e-4f) return false;
            float t = (level - r.origin.y) / r.direction.y;
            Vector3 p = r.origin + r.direction * t;
            g = new Vector2(p.x, -p.z);
            return true;
        }

        // the direction on the ground from what is under one screen point to what is under another, measured as yaw is
        double Way(Vector2 a, Vector2 b) => GroundAt(a, out var p) && GroundAt(b, out var q) ? System.Math.Atan2(q.x - p.x, q.y - p.y) : double.NaN;

        // while a tool works with one finger, two of them move the map and tilt nothing
        bool Tilting(Vector2 a, Vector2 b)
        {
            float k = 1 / Mathf.Max(1, Screen.dpi / 160f); if (twist.On) tilt.Not(); Vector2 da = (a - a0) * k, db = (b - b0) * k, way = (b - a) * k; float d = (float)tilt.Turn(da.x, da.y, db.x, db.y, way.x, way.y);
            if (!tilt.On) return false; Moves++; leanTo = -1; wish = Mathf.Clamp((d > 0 ? Mathf.Max(wish, pitch) : wish) + d, .30f, (float)Tilt.MOST); return true;
        }

        // Keep the ground point g under the screen point (cam.tx += pan.g - groundAt(x,y)).
        void Hold(Vector2 g, Vector2 screen)
        {
            if (!GroundAt(screen, out var now)) return;
            if (Follow != null && grab && (screen - grabAt).magnitude > 8 * Mathf.Max(1, Screen.dpi / 160f)) Follow = null;
            if (two || (screen - grabAt).magnitude > Tap) Moves++; tx += g.x - now.x; tz += g.y - now.y; Apply();
        }

        // Change the distance and keep the ground under the screen point where it was.
        void ZoomAt(float factor, Vector2 screen)
        {
            bool had = GroundAt(screen, out var g0);
            dist *= factor; Moves++; Apply();
            if (had) Hold(g0, screen);
        }

        void StartGrab(Vector2 screen)
        {
            fling.Stop();
            grab = (OverUI == null || !OverUI(screen)) && GroundAt(screen, out grabG); grabAt = screen;
        }

        void LateUpdate()
        {
            if (blend < 1) blend = Mathf.Min(1, blend + Mathf.Min(Time.deltaTime, .05f) / blendFor); WalkK = Walk != null ? onward ? 1 : blend : 1 - blend; if (blend >= 1 && Walk == null) WalkK = 0;
            if (View != null) View.Quiet = Walk != null || Hush; if (Walk != null) { Strolls(); Apply(); return; }
            float heldX = tx, heldZ = tz; bool held = grab;
            if (Input.touchCount >= 2)
            {
                grab = false; fling.Stop();
                Touch a = Input.GetTouch(0), b = Input.GetTouch(1);
                Vector2 m = (a.position + b.position) * .5f;
                float len = (b.position - a.position).magnitude;
                if (!two) { two = true; pinch0 = len; mid0 = m; twist.Begin(); tilt.Begin(); a0 = a.position; b0 = b.position; }
                else if (Tilts && PanEnabled && Tilting(a.position, b.position)) { pinch0 = len; mid0 = m; a0 = a.position; b0 = b.position; }
                else
                {
                    // the ground under the old centre of the fingers moves to the new centre, zoomed by the pinch
                    bool had = GroundAt(mid0, out var g0);
                    yaw += (float)twist.Turn(Way(a0, b0) - Way(a.position, b.position), len / Mathf.Max(1, Screen.dpi / 160f)); a0 = a.position; b0 = b.position;      // step U849
                    if (len > 8 && pinch0 > 8) dist *= pinch0 / len; Apply();
                    if (had) Hold(g0, m);
                    pinch0 = len; mid0 = m;
                }
            }
            else
            {
                bool pinched = two; two = false;
                if (Input.touchCount == 1)
                {
                    Touch t = Input.GetTouch(0);
                    if (t.phase == TouchPhase.Began || pinched && t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled) StartGrab(t.position);   // after a pinch the finger left goes on with the map (step U688)
                    else if (t.phase == TouchPhase.Moved && grab && PanEnabled) Hold(grabG, t.position);
                    else if (t.phase == TouchPhase.Ended) Let(t.position);
                    else if (t.phase == TouchPhase.Canceled) { grab = false; fling.Stop(); }
                }
                else if (Input.touchSupported)
                {
                    grab = false;
                }
                else
                {
                    Vector2 mp = Input.mousePosition;
                    if (Input.GetMouseButtonDown(0)) { mouseDown = true; StartGrab(mp); }
                    if (Input.GetMouseButtonUp(0)) { mouseDown = false; Let(mp); }
                    if (Input.GetMouseButtonDown(1)) { rightDown = true; lastMouse = mp; }
                    if (Input.GetMouseButtonUp(1)) rightDown = false;
                    if (mouseDown && grab && PanEnabled && mp != lastMouse) Hold(grabG, mp);
                    if (rightDown && mp != lastMouse) { Moves++; yaw -= (mp.x - lastMouse.x) * .008f; pitch -= (mp.y - lastMouse.y) * .004f; }
                    lastMouse = mp;
                    float wheel = Input.mouseScrollDelta.y;   // one notch is about deltaY 100 in the browser
                    if (wheel != 0 && (OverUI == null || !OverUI(mp))) ZoomAt(Mathf.Exp(-wheel * .12f), mp);
                }
            }
            if (held && grab) fling.Held(tx - heldX, tz - heldZ, Time.unscaledDeltaTime);
            else if (fling.On && (Follow != null || Input.mouseScrollDelta.y != 0)) fling.Stop();
            else if (fling.Step(Time.unscaledDeltaTime, out double gx, out double gz))
            { tx += (float)gx; tz += (float)gz; Apply(); }
            if (Follow != null)
            {
                float k = Mathf.Min(1, Mathf.Min(Time.deltaTime, .05f) * 3.2f);
                var to = followAt(); to = Behind(to.x, to.y, High(to.x, to.y), dist); tx += (to.x - tx) * k; tz += (to.y - tz) * k;
                if (followD > 0) { dist += (followD - dist) * k; if (Mathf.Abs(dist - followD) < .05f) followD = 0; }
            }
            Descend();
            if (Tilts) Lie(); if (Spin != 0) { Moves++; yaw += Spin * Mathf.Min(Time.deltaTime, .05f) * 1.6f; }
            if (flying)
            {
                bool touched = Input.GetMouseButtonDown(0) || Input.GetMouseButton(1) || Input.mouseScrollDelta.y != 0;
                for (int k = 0; k < Input.touchCount; k++) { var ph = Input.GetTouch(k).phase; if (ph == TouchPhase.Began || ph == TouchPhase.Moved) touched = true; }
                if (touched) flying = false;
                else
                {
                    float e = 1f - Mathf.Exp(-4f * Time.deltaTime);
                    if (flyStraight) yaw += Mathf.DeltaAngle(yaw * Mathf.Rad2Deg, YAW * Mathf.Rad2Deg) * Mathf.Deg2Rad * e;      // step U849: «К поселению» also turns the map back
                    var to = Behind(flyX, flyZ, flyUp, flyDist); tx += (to.x - tx) * e; tz += (to.y - tz) * e; dist += (flyDist - dist) * e;
                    if (Mathf.Abs(tx - to.x) + Mathf.Abs(tz - to.y) < .05f && Mathf.Abs(dist - flyDist) < .1f && (!flyStraight || Mathf.Abs(Mathf.DeltaAngle(yaw * Mathf.Rad2Deg, YAW * Mathf.Rad2Deg)) < .5f)) flying = false;
                }
            }
            Apply();
        }
    }
}
