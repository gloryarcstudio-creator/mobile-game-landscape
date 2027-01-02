// Step U1276: the dog one plays with, with its fur (scene: Core/Wooflife, hair: Core/Wooffur, drawn by FurView): one skin over trunk, neck and legs that follows the bones in each frame, the bushy tail, and the pieces of the head.
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    sealed class WoofView
    {
        sealed class Shape { public Woofskin Hide; public Pussskin Tail; public Pussskin[] Pieces; }
        // a skin that bends: its mesh and the arrays from which it is filled
        sealed class Bent { public Mesh Mesh; public double[] Pos, Nor, Way; public Vector3[] V, N; public readonly List<Vector4> Lies = new List<Vector4>(); public void Fill(double[] comb) { for (int k = 0; k < V.Length; k++) { V[k] = new Vector3((float)Pos[k * 3], (float)Pos[k * 3 + 1], -(float)Pos[k * 3 + 2]); N[k] = new Vector3((float)Nor[k * 3], (float)Nor[k * 3 + 1], -(float)Nor[k * 3 + 2]); Lies[k] = comb == null ? new Vector4((float)Way[k * 3], (float)Way[k * 3 + 1], -(float)Way[k * 3 + 2], Lies[k].w) : new Vector4((float)comb[k * 4], (float)comb[k * 4 + 1], -(float)comb[k * 4 + 2], (float)comb[k * 4 + 3]); } Mesh.vertices = V; Mesh.normals = N; Mesh.SetUVs(1, Lies); } }
        sealed class Coat { public Task<Shape> Work; public Woofskin Hide; public double[] Comb; public Bent Body, Tail; public readonly Mesh[] Pieces = new Mesh[Herds.WOOFPIECES]; public bool Ready => Body != null; }
        readonly Coat[] coats = new Coat[Woofing.DOGS]; readonly Furs furs = new Furs(.190f, .032f, true); bool none;

        static Bent Made(string name, Pussskin s, bool rest) { var b = new Bent(); b.Mesh = Furs.Made(name, s, b.Lies, rest); b.Mesh.MarkDynamic(); int n = s.Comb.Length / 4; b.Pos = new double[n * 3]; b.Nor = new double[n * 3]; b.Way = new double[n * 3]; b.V = new Vector3[n]; b.N = new Vector3[n]; return b; }
        public bool Ready(int dog)
        {
            if (none || !furs.Ready()) return false; var c = coats[dog] ??= new Coat(); if (c.Ready) return true; if (c.Work == null) { System.Func<Shape> make = () => { var s = new Shape { Hide = Herds.Woofhide(dog), Tail = Herds.Wooftail(dog), Pieces = new Pussskin[Herds.WOOFPIECES] }; for (int k = 0; k < Herds.WOOFPIECES; k++) s.Pieces[k] = Herds.Woofpiece(k, dog); return s; }; c.Work = Distant.Beside ? Task.Run(make) : Task.FromResult(make()); }
            if (!c.Work.IsCompleted) return false; if (c.Work.Status != TaskStatus.RanToCompletion) { none = true; Debug.LogError("TerraMir: the dog was not shaped: " + c.Work.Exception?.InnerException?.Message); return false; } var done = c.Work.Result; var lies = new List<Vector4>(); for (int k = 0; k < Herds.WOOFPIECES; k++) c.Pieces[k] = Furs.Made("Dog " + dog + " " + k, done.Pieces[k], lies); c.Hide = done.Hide; c.Comb = done.Tail.Comb; c.Tail = Made("Dog's tail " + dog, done.Tail, false); c.Body = Made("Dog " + dog, done.Hide.Rest, true); c.Work = null; return true;
        }

        public void Draw(Wooflife life)
        {
            if (!life.On || !Ready(life.Dog)) return; var c = coats[life.Dog]; var home = Boatcloth.ThreeM(life.Home); var bones = life.Bones; furs.Sheen = life.Dog == 1 ? 1.5f : 1; Herds.Woofbend(c.Hide, bones.At, c.Body.Pos, c.Body.Nor, c.Body.Way); c.Body.Fill(null); Herds.Pussbend(bones.Tail, c.Tail.Pos, c.Tail.Nor, c.Comb, Herds.Woofwide); c.Tail.Fill(c.Comb);
            var hand = life.Palm; furs.Draw(home, home, c.Body.Mesh, hand, true); furs.Draw(home, home, c.Tail.Mesh, hand); void One(double[] at, int piece, bool small = false) => furs.Draw(home, Boatcloth.ThreeM(at), c.Pieces[piece], hand, false, small); One(life.Rolled(bones.Head), Herds.WOOFHEAD); One(life.Rolled(bones.Jaw), Herds.WOOFCHIN, true); for (int k = 0; k < 2; k++) { One(life.Rolled(bones.Ear[k]), k == 0 ? Herds.WOOFEARL : Herds.WOOFEARR); One(life.Lid(k), Herds.WOOFLIDU, true); One(life.Lid(k + 2), Herds.WOOFLIDD, true); }
        }
        public void Destroy() { foreach (var c in coats) if (c != null) { foreach (var m in c.Pieces) if (m != null) Object.Destroy(m); if (c.Body != null) { Object.Destroy(c.Body.Mesh); Object.Destroy(c.Tail.Mesh); } } furs.Destroy(); }
    }
}
