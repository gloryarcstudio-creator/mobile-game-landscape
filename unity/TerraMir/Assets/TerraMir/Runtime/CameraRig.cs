// Camera like the prototype's: it orbits a ground point (tx, tz) at a distance, pitch and yaw
// (applyCam() in landscape.html), with the same limits. Touch (Glory's design from version 74): one finger pans
// in camera mode, two fingers pan and pinch to zoom, no twist; the arrow buttons turn the camera (Spin).
// Mouse: left drag pans, right drag turns, wheel zooms.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class CameraRig : MonoBehaviour
    {
        public float tx = 17.45f, tz = 13.95f, yaw = .19f, pitch = .72f, dist = 35f;
        public bool PanEnabled = true;   // off while a land tool uses the single finger
        public float Spin;               // -1, 0 or 1 while an arrow button is held (cam.yaw += spin*dt*1.6)
        public LandView View;
        Camera cam;
        Vector2 lastMouse; bool mouseDown, rightDown;
        float pinch0; Vector2 mid0; bool two;

        void Awake()
        {
            cam = GetComponent<Camera>();
            cam.nearClipPlane = .5f; cam.farClipPlane = 300f;
        }

        public void Apply()
        {
            int W = View != null ? View.Land.W : 70, H = View != null ? View.Land.H : 130;
            dist = Mathf.Clamp(dist, 9, 84); tx = Mathf.Clamp(tx, 1, W - 1); tz = Mathf.Clamp(tz, 1, H - 1);
            pitch = Mathf.Clamp(pitch, .25f, 1.45f);
            float cp = Mathf.Cos(pitch), sp = Mathf.Sin(pitch);
            transform.position = LandView.ToWorld(tx + dist * cp * Mathf.Sin(yaw), 1.2 + dist * sp, tz + dist * cp * Mathf.Cos(yaw));
            transform.LookAt(LandView.ToWorld(tx, 1.2, tz));
            cam.fieldOfView = Screen.width < Screen.height ? 44 : 32;
        }

        // Move the look-at point by a screen-space drag (pixels).
        void Pan(Vector2 d)
        {
            float k = dist * 1.1f / Mathf.Max(200, Screen.height);
            // camera right and forward on the ground, in prototype coordinates
            float rx = Mathf.Cos(yaw), rz = -Mathf.Sin(yaw), fx = -Mathf.Sin(yaw), fz = -Mathf.Cos(yaw);
            tx -= (d.x * rx + d.y * fx) * k;
            tz -= (d.x * rz + d.y * fz) * k;
        }

        void LateUpdate()
        {
            if (Input.touchCount >= 2)
            {
                Touch a = Input.GetTouch(0), b = Input.GetTouch(1);
                Vector2 m = (a.position + b.position) * .5f, v = b.position - a.position;
                float len = Mathf.Max(1, v.magnitude);
                if (!two) { two = true; pinch0 = len; mid0 = m; }
                else
                {
                    if (len > 8 && pinch0 > 8) dist *= pinch0 / len;
                    pinch0 = len;
                    Pan(m - mid0); mid0 = m;
                }
            }
            else
            {
                two = false;
                if (Input.touchCount == 1)
                {
                    Touch t = Input.GetTouch(0);
                    if (PanEnabled && t.phase == TouchPhase.Moved) Pan(t.deltaPosition);
                }
                else
                {
                    Vector2 mp = Input.mousePosition;
                    if (Input.GetMouseButtonDown(0)) { mouseDown = true; lastMouse = mp; }
                    if (Input.GetMouseButtonUp(0)) mouseDown = false;
                    if (Input.GetMouseButtonDown(1)) { rightDown = true; lastMouse = mp; }
                    if (Input.GetMouseButtonUp(1)) rightDown = false;
                    if (mouseDown && PanEnabled) Pan(mp - lastMouse);
                    if (rightDown) { yaw += (mp.x - lastMouse.x) * .006f; pitch -= (mp.y - lastMouse.y) * .004f; }
                    lastMouse = mp;
                    float wheel = Input.mouseScrollDelta.y;
                    if (wheel != 0) dist *= Mathf.Pow(.9f, wheel);
                }
            }
            if (Spin != 0) yaw += Spin * Mathf.Min(Time.deltaTime, .05f) * 1.6f;
            Apply();
        }
    }
}
