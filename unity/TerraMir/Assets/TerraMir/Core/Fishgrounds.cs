// Step U1262: by every far land there is one place where the water seethes: small fish leap there all the time. Whoever comes near with the own boat (Core/Freesail) hears of it, a fish is drawn on the sea chart, and the fish of that
// land bites there (Core/Boatcast).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Freesail
    {
        public sealed class Fishground { public int Land; public double X, Z; public bool Told; }
        public const double ANGLES = 3.6, SEETHES = 12, CALLS = 7; public readonly List<Fishground> Grounds = new List<Fishground>(); public Boatcast Rod; public Action<double, double, double, double> Leaps; double leap;      // so near one catches the fish of that land; so far off they leap; so far off somebody notices it
        public Fishground Ground(int land1) => Grounds.Find(q => q.Land == land1); public bool Angled1 => Rod != null && Rod.Fishing != Angling.Bout.None; static string Groundkey(int k) => "fish" + k; public bool Charts(Fishground q) => Chart.Knows(Groundkey(q.Land));
        public int Offshore { get { int i = (int)Math.Floor(Me.Helm.X), j = (int)Math.Floor(Me.Helm.Z); return land.Inb(i, j) ? sea.Near[j * land.W + i] : 1; } }
        // the one that is near enough to fish there, with a fish nobody has caught yet
        public Fishground Bites => !On || Ph != "" || Rod == null ? null : Grounds.Find(q => Hyp(q.X - Me.Helm.X, q.Z - Me.Helm.Z) < ANGLES && Rod.Log.Times[Catch.Native(q.Land)] == 0);

        // near: the cells where the boat gets to. Always the same place, for the water does not change
        void Seethe(List<int> near)
        {
            Grounds.Clear(); leap = 0; int w = land.W; var may = new List<(int c, double cost)>[Voyage.LANDS.Length]; for (int k = 0; k < may.Length; k++) may[k] = new List<(int, double)>(); foreach (int c in near)
            {
                int i = c % w, j = c / w; if (sea.Near[c] > 4) continue; int k = 0; double off = 9; for (int b = -3; b <= 3; b++) for (int a = -3; a <= 3; a++) { if (!land.Inb(i + a, j + b)) continue; int o = (j + b) * w + i + a; if (land.Region[o] <= 0 || land.Region[o] >= may.Length || land.Heights[o] < 2) continue; double d = Hyp(a, b); if (d < off) { off = d; k = land.Region[o]; } } if (k == 0 || !lands.LandOpen(k)) continue;
                double wild = Math.Sin(c * 12.9898 + k * 78.233) * 43758.5453; double cost = .9 * Math.Abs(off - 2.3) + 1.4 * (wild - Math.Floor(wild)); foreach (var b in sites.List) if ((b.T == "pier" || b.T == Shipwrights.KIND || b.T == Cruise.KIND) && Hyp(b.I + 1 - i, b.J + 1 - j) < 7) cost += 4; foreach (var h in Hoards.List) if (h.Lies && Hyp(h.Bx - i, h.Bz - j) < 3) cost += 2; may[k].Add((c, cost));
            }
            // not two of them side by side in a strait
            for (int k = 1; k < may.Length; k++) { int best = -1; double least = 1e9; foreach (var (c, cost) in may[k]) { double all = cost; foreach (var q in Grounds) all += Math.Max(0, 1 - Hyp(q.X - c % w - .5, q.Z - c / w - .5) / 12) * 5; if (all < least) { least = all; best = c; } } if (best >= 0) Grounds.Add(new Fishground { Land = k, X = best % w + .5, Z = best / w + .5 }); }
        }
        void Seethes(double dt)
        {
            if (Grounds.Count == 0 || (leap -= dt) > 0) return; leap = .12 + .24 * Rand(); foreach (var q in Grounds)
            {
                double far = Hyp(q.X - Me.Helm.X, q.Z - Me.Helm.Z); if (far > SEETHES) continue; double a = Rand() * 2 * Math.PI, r = .75 * Math.Sqrt(Rand()), x = q.X + r * Math.Sin(a), z = q.Z + r * Math.Cos(a), b = a + 1.6 + 2 * Rand(), l = .30 + .28 * Rand(), x1 = x + l * Math.Sin(b), z1 = z + l * Math.Cos(b); if (Hyp(x - Me.Helm.X, z - Me.Helm.Z) < .8 || Hyp(x1 - Me.Helm.X, z1 - Me.Helm.Z) < .8 || !Watery(x, z) || !Watery(x1, z1)) { leap = .05; return; } Leaps?.Invoke(x, z, x1, z1); if (Rand() < .3 && far < 6) Hiss(1500 + 500 * Rand(), 700, .12, .006, .9); return;
            }
        }
        // somebody sees it from the boat
        bool Seen1()
        {
            if (Now != null || Rod == null || since < GAP || Sailed < 1) return false; var h = Me.Helm; Fishground best = null; double least = CALLS; foreach (var q in Grounds) { double d = Hyp(q.X - h.X, q.Z - h.Z); if (!q.Told && d < least) { least = d; best = q; } } if (best == null) return false; best.Told = true; bool fresh = Chart.Enter(Groundkey(best.Land)), met = Rod.Log.Times[Catch.Native(best.Land)] > 0;
            Now = new Cruise.Sight { Key = Groundkey(best.Land), Name = "Рыбное место", Says = met ? "Вода так и кипит! Здесь живёт " + Lowered(Catch.KINDS[Catch.Native(best.Land)].Name) : "Вода так и кипит! Остановитесь рядом и порыбачьте", X = best.X, Y = LandShape.WATER, Z = best.Z, Far = CALLS + 1, Told = true, Who = Guests.Count == 0 ? -1 : (int)(Rand() * Guests.Count) % Guests.Count }; since = 0; Heard?.Invoke(fresh ? "ground" : "sight"); return true;
        }
        public static string Lowered(string s) => char.ToLowerInvariant(s[0]) + s.Substring(1);
    }
}
