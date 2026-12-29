// Step U1082: work that is done beside the game, on the other cores of the phone: the first to come is the first to be done. Who cannot wait for a piece of work (Need) does it at once if nobody has begun it, and
// waits for it if somebody has. The main thread begins it and takes what has come of it.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace TerraMir
{
    public static class Hands
    {
        const int MOST = 4;          // so many threads
        public sealed class Job { internal Action Do; internal int State; internal Exception Fault; public string Name; public bool Done { get { lock (gate) return State == 2; } } public bool Failed => Fault != null; }      // 0: nobody has it, 1: at work, 2: done
        static readonly object gate = new object(); static readonly Queue<Job> todo = new Queue<Job>(); static int busy;

        // a new scene: what the last one has asked for and nobody has begun is not wanted any more
        public static void Clear() { lock (gate) todo.Clear(); }

        public static Job Begin(string name, Action what)
        {
            var j = new Job { Name = name, Do = what }; lock (gate) { todo.Enqueue(j); if (busy >= Mathf.Clamp(SystemInfo.processorCount - 1, 1, MOST)) return j; busy++; } Task.Run(Work); return j;
        }
        // false: it went wrong, and the log says how
        public static bool Need(Job j)
        {
            bool mine; lock (gate) { while (j.State == 1) Monitor.Wait(gate); mine = j.State == 0; if (mine) j.State = 1; } if (mine) Run(j);
            if (j.Fault == null) return true; Debug.LogError("work on " + j.Name + ": " + j.Fault); return false;
        }
        static void Work()
        {
            while (true)
            {
                Job j; lock (gate) { do { if (todo.Count == 0) { busy--; return; } j = todo.Dequeue(); } while (j.State != 0); j.State = 1; } Run(j);
            }
        }
        static void Run(Job j) { try { j.Do(); } catch (Exception e) { j.Fault = e; } j.Do = null; lock (gate) { j.State = 2; Monitor.PulseAll(gate); } }
    }
}
