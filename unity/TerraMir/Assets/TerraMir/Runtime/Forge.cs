using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    // Step U863: the thousand models of animals and things are shaped by code (Core/Herds and the others), and one after another they kept the first picture waiting: nearly half of the start. Now all
    // the cores of the phone shape them, in the order in which HenView asks for them, while the rest of the scene is still put together. What is asked for before anybody has begun it is made on the spot.
    public static class Forge
    {
        public static int Hands = -1;                  // threads; −1: as many as the phone can spare, 0: none
        const int ROOM = 1200000;                      // so many corners may wait to be fetched, about fifty megabytes

        sealed class Job { public BuildingMesh B; public Draft D; public int State; }                   // 0: nobody has it, 1: at work, 2: ready, 3: gone
        sealed class Shift { public Job[] Jobs; public Dictionary<BuildingMesh, int> At; public int Next, Passed, Waiting; public bool Gamma, Over; }
        static Shift now; static List<BuildingMesh> animals;

        // the scene is being put together: the animals are read, and work begins
        public static void Begin(bool gamma)
        {
            End(); int hands = Hands >= 0 ? Hands : Mathf.Clamp(SystemInfo.processorCount - 1, 1, 6); var bytes = Resources.Load<TextAsset>("TerraMir/critters"); if (hands == 0 || bytes == null) return;
            animals = BuildingMesh.Read(bytes.bytes); var s = new Shift { Gamma = gamma, Jobs = new Job[animals.Count], At = new Dictionary<BuildingMesh, int>(animals.Count) }; for (int k = 0; k < animals.Count; k++) { s.Jobs[k] = new Job { B = animals[k] }; s.At[animals[k]] = k; }
            now = s; for (int k = 0; k < hands; k++) Task.Run(() => Work(s));
        }
        // read once: whoever asks takes them away
        public static List<BuildingMesh> Animals() { var a = animals; animals = null; return a; }
        public static void End() { var s = now; now = null; animals = null; if (s != null) lock (s) { s.Over = true; Monitor.PulseAll(s); } }

        static void Work(Shift s)
        {
            while (true)
            {
                Job j; lock (s) { while (!s.Over && s.Next < s.Jobs.Length && s.Waiting > ROOM) Monitor.Wait(s); if (s.Over || s.Next >= s.Jobs.Length) return; j = s.Jobs[s.Next++]; if (j.State != 0) continue; j.State = 1; }
                Draft d = null; BuildingView.Living = true; try { d = BuildingView.Drafted(j.B, s.Gamma); } catch (Exception) { } finally { BuildingView.Living = false; }      // it goes wrong once more where it is asked for, and is told there
                lock (s) { j.D = d; j.State = 2; if (d != null) s.Waiting += d.V.Length; Monitor.PulseAll(s); }
            }
        }

        // null: make it yourself
        internal static Draft Take(BuildingMesh b, bool gamma)
        {
            var s = now; if (s == null || s.Gamma != gamma || !s.At.TryGetValue(b, out int k)) return null;
            lock (s)
            {
                for (; s.Passed < k; s.Passed++) if (s.Jobs[s.Passed].State != 1) Fetch(s, s.Jobs[s.Passed]);       // nobody asked for these
                var j = s.Jobs[k]; if (j.State == 0) { j.State = 3; return null; } while (j.State == 1) Monitor.Wait(s); var d = Fetch(s, j); Monitor.PulseAll(s); return d;
            }
        }
        static Draft Fetch(Shift s, Job j) { var d = j.D; j.D = null; j.State = 3; if (d != null) s.Waiting -= d.V.Length; return d; }
    }
}
