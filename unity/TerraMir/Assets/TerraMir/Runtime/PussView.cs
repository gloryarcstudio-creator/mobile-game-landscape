// Step U1275: the cat that is stroked, with its coat (scene: Core/Pusslife, hair: Core/Pussfur, drawn by FurView): what has no hair, the eyes, the nose, the whiskers, is the scene's own.
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class PussView
    {
        sealed class Coat { public Task<Pussskin[]> Work; public readonly Mesh[] Pieces = new Mesh[Herds.PUSSPIECES]; public Mesh Tail; public double[] Comb; public Vector3[] V, N; public readonly List<Vector4> Lies = new List<Vector4>(); public bool Ready => Tail != null; }
        readonly Coat[] coats = new Coat[Purring.CATS]; readonly Furs furs = new Furs(.150f); bool none; readonly double[] pos = new double[(Herds.TAILS * Herds.TAILW + 1) * 3], nor = new double[(Herds.TAILS * Herds.TAILW + 1) * 3];

        // the coat of this cat, shaped on another thread; false: not there yet
        public bool Ready(int cat)
        {
            if (none || !furs.Ready()) return false; var c = coats[cat] ??= new Coat(); if (c.Ready) return true; if (c.Work == null) { System.Func<Pussskin[]> make = () => { var all = new Pussskin[Herds.PUSSPIECES + 1]; for (int k = 0; k < Herds.PUSSPIECES; k++) all[k] = Herds.Pusscoat(k, cat); all[Herds.PUSSPIECES] = Herds.Pusstail(cat); return all; }; c.Work = Distant.Beside ? Task.Run(make) : Task.FromResult(make()); }
            if (!c.Work.IsCompleted) return false; if (c.Work.Status != TaskStatus.RanToCompletion) { none = true; Debug.LogError("TerraMir: the cat was not shaped: " + c.Work.Exception?.InnerException?.Message); return false; } var done = c.Work.Result; for (int k = 0; k < Herds.PUSSPIECES; k++) c.Pieces[k] = Furs.Made("Cat " + cat + " " + k, done[k], c.Lies); var tail = done[Herds.PUSSPIECES]; c.Comb = tail.Comb; c.V = new Vector3[c.Comb.Length / 4]; c.N = new Vector3[c.V.Length]; c.Tail = Furs.Made("Cat's tail " + cat, tail, c.Lies); c.Tail.MarkDynamic(); c.Work = null; return true;
        }

        public void Draw(Pusslife life)
        {
            if (!life.On || !Ready(life.Cat)) return; var c = coats[life.Cat]; var home = Boatcloth.ThreeM(life.Home); furs.Sheen = life.Cat == 2 ? 1.5f : 1; Herds.Pussbend(life.Tail, pos, nor, c.Comb); for (int k = 0; k < c.V.Length; k++) { c.V[k] = new Vector3((float)pos[k * 3], (float)pos[k * 3 + 1], -(float)pos[k * 3 + 2]); c.N[k] = new Vector3((float)nor[k * 3], (float)nor[k * 3 + 1], -(float)nor[k * 3 + 2]); c.Lies[k] = new Vector4((float)c.Comb[k * 4], (float)c.Comb[k * 4 + 1], -(float)c.Comb[k * 4 + 2], (float)c.Comb[k * 4 + 3]); } c.Tail.vertices = c.V; c.Tail.normals = c.N; c.Tail.SetUVs(1, c.Lies);
            var hand = life.Palm; void One(double[] at, Mesh piece) => furs.Draw(home, Boatcloth.ThreeM(at), piece, hand); furs.Draw(home, home, c.Tail, hand); One(life.Body, c.Pieces[Herds.PUSSBODY]); for (int k = 0; k < 2; k++) { One(life.Leg(k), c.Pieces[Herds.PUSSLEG]); One(life.Ear(k), c.Pieces[k == 0 ? Herds.PUSSEARL : Herds.PUSSEARR]); One(life.Lid(k), c.Pieces[Herds.PUSSLIDU]); One(life.Lid(k + 2), c.Pieces[Herds.PUSSLIDD]); } One(life.Head, c.Pieces[Herds.PUSSHEAD]);
        }
        public void Destroy() { foreach (var c in coats) if (c != null) { foreach (var m in c.Pieces) if (m != null) Object.Destroy(m); if (c.Tail != null) Object.Destroy(c.Tail); } furs.Destroy(); }
    }
}
