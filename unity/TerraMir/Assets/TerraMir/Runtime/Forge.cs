using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    // Step U863: the thousand models of animals and things are shaped by code (Core/Herds and the others), on all the cores of the phone. Step U876: and only those that are seen. In five minutes of play a fifth
    // of them come into the picture; all the others kept the start waiting and lay in memory. A model is there from the start as a name with bounds; Draws asks for it when one of its places is in the picture,
    // a thread shapes it, skin and all, and a frame or two later it is drawn. Whoever reads the numbers of such a model wakes it first (Wake).
    public static class Forge
    {
        public static bool Beside = true;              // false: on the spot, as soon as it is drawn (pictures of the stand)
        const int A_FRAME = 60000, HANDS = 4;          // so many corners go to the engine in one frame, so many threads at most

        sealed class Job { public Mesh M; public BuildingMesh B; public string Own; public bool Gamma, Asked; public Draft D; public int State; public Exception Fault; }                   // 0: nobody has it, 1: at work, 2: shaped
        static readonly Dictionary<Mesh, Job> asleep = new Dictionary<Mesh, Job>(); static readonly Queue<Job> todo = new Queue<Job>(), done = new Queue<Job>(); static readonly object gate = new object(); static int busy;
        public static int Asleep => asleep.Count; public static int Woken { get; private set; }

        // a new scene: what was left of the last one goes
        public static void Begin() { lock (gate) { todo.Clear(); done.Clear(); } asleep.Clear(); aloft.Clear(); Woken = 0; }

        internal static Mesh Lay(BuildingMesh b, bool gamma)
        {
            var m = new Mesh { name = "Building " + Herds.Grounded(b.Type), bounds = About(b) }; asleep[m] = new Job { M = m, B = b, Gamma = gamma }; if (BuildingView.Soft && Herds.Flies(b.Type)) aloft[m] = new Wings { B = b, Gamma = gamma }; return m;
        }

        // step U1083: one of our own models, which no exported one stands for (BuildingView.Figure): how large it is nobody knows before it is shaped, and none of them is larger than this
        internal static Mesh Lay(string own, bool gamma) { var m = new Mesh { name = "Building " + own, bounds = new Bounds(new Vector3(0, .5f, 0), Vector3.one * 3) }; asleep[m] = new Job { M = m, Own = own, Gamma = gamma }; return m; }

        // step U999: the same bird as it is in the air, without folded wings and with its legs drawn up. It is shaped when the bird first flies; until then the standing one is drawn on
        sealed class Wings { public BuildingMesh B; public bool Gamma; public Mesh Up; }
        static readonly Dictionary<Mesh, Wings> aloft = new Dictionary<Mesh, Wings>();
        public static Mesh Aloft(Mesh m, bool flies)
        {
            if (!flies || m == null || !aloft.TryGetValue(m, out var w)) return m; w.Up ??= Lay(w.B.As(w.B.Type + Herds.ALOFT), w.Gamma); return Up(w.Up) ? w.Up : m;
        }
        // it may be shaped a little larger than the page has it
        static Bounds About(BuildingMesh b)
        {
            int n = b.N; if (n == 0) return new Bounds(); if (b.Box is float[] q) return Larger(new Vector3(q[0], q[1], -q[5]), new Vector3(q[3], q[4], -q[2])); var least = Vector3.positiveInfinity; var most = Vector3.negativeInfinity;
            for (int k = 0; k < n; k++) { b.World(k, out double x, out double y, out double z); var at = LandView.ToWorld(x, y, z); least = Vector3.Min(least, at); most = Vector3.Max(most, at); } b.Rest(); return Larger(least, most);
        }
        static Bounds Larger(Vector3 least, Vector3 most) => new Bounds((least + most) * .5f, (most - least) * 1.5f + Vector3.one * .1f);

        // whether there is something to draw; if not, it is asked for
        public static bool Up(Mesh m)
        {
            if (m == null || !asleep.TryGetValue(m, out var j)) return true; if (!Beside || Draws.Pressing) { Wake(j); return true; } if (j.Asked) return false;
            j.Asked = true; lock (gate) { todo.Enqueue(j); if (busy >= Mathf.Clamp(SystemInfo.processorCount - 1, 1, HANDS)) return false; busy++; } Task.Run(Work); return false;
        }
        public static bool Sleeps(Mesh m) => m != null && asleep.ContainsKey(m);
        public static bool Lens => AlbumView.Now != null && AlbumView.Now.Opens;          // the notebook takes a photograph in this very frame
        public static void Wake(Mesh m) { if (m != null && asleep.TryGetValue(m, out var j)) Wake(j); }
        static void Wake(Job j)
        {
            bool mine; lock (gate) { while (j.State == 1) Monitor.Wait(gate); mine = j.State == 0; if (mine) j.State = 1; } if (mine) Shape(j); Give(j);
        }

        static void Work()
        {
            while (true)
            {
                Job j; lock (gate) { do { if (todo.Count == 0) { busy--; return; } j = todo.Dequeue(); } while (j.State != 0); j.State = 1; } Shape(j); lock (gate) done.Enqueue(j);
            }
        }
        static void Shape(Job j)
        {
            bool was = BuildingView.Living; BuildingView.Living = true; try { j.D = j.Own != null ? BuildingView.Own(j.Own, j.Gamma) : BuildingView.Drafted(j.B, j.Gamma); } catch (Exception e) { j.Fault = e; } BuildingView.Living = was; lock (gate) { j.State = 2; Monitor.PulseAll(gate); }
        }
        // every frame
        public static void Step()
        {
            for (int left = A_FRAME; left > 0;) { Job j; lock (gate) { if (done.Count == 0) return; j = done.Dequeue(); } if (j.D != null) left -= j.D.V.Length; Give(j); }
        }
        static void Give(Job j)
        {
            if (!asleep.TryGetValue(j.M, out var own) || own != j) return; asleep.Remove(j.M); Woken++; if (j.Fault != null) Debug.LogError("shape of " + (j.Own ?? j.B.Type) + ": " + j.Fault); else if (j.M != null) j.D?.Into(j.M); j.D = null; j.B?.Rest();
        }
    }
}
