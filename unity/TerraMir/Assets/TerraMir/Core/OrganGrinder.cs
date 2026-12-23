// The organ grinder (step U578), the prototype's updateOrgan139 (OG, ogStart, ogPose): in the summer by day (eve under .55), not in rain over
// .3, the view within 40. The nearest free resident walks to a lawn cell within 6 of the view with a house within 5, the nearest to the
// view first. States: go → play: he turns three-quarters to the camera, the barrel organ stands on its pole .16 before him, the crank turns
// once a bar, the parrot on the lid bobs on each beat; the waltz OG_TUNE is played three times (.32 s a beat). Every second one of the
// children at home within 8 may run up (Kids.Organ, four at most) to dance beside him. The first waltz near the view goes in the chronicle,
// with a message. The music is not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class OrganGrinder : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "play" };
        static readonly int[] TUNE = { 1, 1, 1, 2, 1, 1, 1, 1, 2, 1, 1, 1, 1, 2, 1, 1, 1, 1, 3 };   // how many beats each note lasts
        static readonly int[] PITCH = { 392, 494, 587, 784, 740, 659, 587, 523, 494, 587, 440, 523, 659, 587, 494, 440, 370, 440, 392 }, BASS = { 196, 147, 131, 196, 220, 147, 147, 196 };   // OG_TUNE, OG_BASS
        public const double BEAT = .32;
        protected override string Hook => "organ";
        public double Face, Until, Bt, Beat, Kt;        // the way he faces, when he goes, to the next note, the beat's swing, to the next child
        public int Note, Notes, Rep;                   // the note of the tune, all notes, how many times it was played
        public Action<double, double> CallKid;         // a child at home near a point may come (null: none)
        public readonly Part Box, Crank, Parrot;

        public OrganGrinder(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 139) : base(land, lands, sites, folk, seed)
        {
            Cool = 120; Box = NewPart("rs_og_box", 1, false); Crank = NewPart("rs_og_crank", 1, false); Parrot = NewPart("rs_og_parrot", 1, false);
        }

        public bool Ok() => EveNow < .55 && !(Wet > .3);   // ogOk

        public bool Start(bool any)
        {
            if (St != "off" || !any && CamDist() > 40) return false;
            double tx = CamX(), tz = CamZ(); int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz); var L = new List<int>(); var houses = sites.List.FindAll(b => b.T == "house" && b.Done);
            for (int j = cj - 6; j <= cj + 6; j++)
                for (int i = ci - 6; i <= ci + 6; i++)
                    if (land.Inb(i, j) && Lawn(land.Idx(i, j)) && houses.Exists(b => Math.Abs(b.I + 1 - i) <= 5 && Math.Abs(b.J + 1 - j) <= 5)) L.Add(land.Idx(i, j));
            double Off(int c) => Hyp(c % land.W + .5 - tx, c / land.W + .5 - tz); Sort(L, (a, b) => Off(a) - Off(b)); SeenFirst(L, 4, c => c);
            for (int s = 0; s < Math.Min(4, L.Count); s++)
            {
                int c = L[s]; double cx = c % land.W + .5, cz = c / land.W + .5; var f = Nearest(cx, cz, 30); if (f == null) { if (folk.Zones) continue; return false; }
                var way = WayTo(f, c); if (way == null) continue;
                X = cx; Z = cz; Notes = 0; Note = 0; Bt = 0; Rep = 0; Until = 0; Kt = 1; Call(f, way, c); return true;
            }
            return false;
        }

        void End() { Free(.6, 1); F = null; St = "off"; Cool = Math.Max(Cool, 180 + Rand() * 120); Hide(); }

        void Play(int note)                            // the note, and under it the bass of the waltz (step U629)
        {
            if (!NearCam(C)) return;
            int b = 0; for (int q = 0; q < note; q++) b += TUNE[q];
            Beep(PITCH[note], TUNE[note] * BEAT * .92, .009, "square"); Beep(PITCH[note] * 2, TUNE[note] * BEAT * .8, .003, "triangle");
            for (int q = 0; q < TUNE[note]; q++) { double low = BASS[(b + q) / 3 % 8]; if ((b + q) % 3 == 0) Beep(low, BEAT * .8, .011, "triangle", 0, q * BEAT); else Beep(low * 1.5, BEAT * .5, .004, "square", 0, q * BEAT); }
        }

        public override void Update(double dt, double t)
        {
            Hide();
            if (St == "off") { if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 180 + Rand() * 120 : 25; return; }
            var f = F; if (St == "go" ? Lost(dt) : Gone || f.State != "idle" || !Ok() && Rep < 3) { End(); return; }
            Folk.Drawn(f, out double px, out double py, out double pz);   // as the last frame drew him
            if (St == "go") { if (!Arr) return; Next("play", 1); Note = 0; Bt = .8; Rep = 0; Until = 0; Beat = 0; Face = Math.Atan2(CamPX() - f.X, CamPZ() - f.Z) + .55; }
            f.Wait = 99; U += dt; f.Rot += Wrap(Face - f.Rot) * Math.Min(1, dt * 5);
            if (Rep < 3)
            {
                f.RotX = -.05;
                if ((Bt -= dt) <= 0) { Play(Note); Notes++; Beat = 1; Bt += TUNE[Note] * BEAT; if (++Note >= TUNE.Length) { Note = 0; Bt += BEAT * 2; if (++Rep >= 3) Until = U + 1.4; } }
                Beat = Math.Max(0, Beat - dt * 6);
                if ((Kt -= dt) <= 0) { Kt = 1; CallKid?.Invoke(X, Z); }
                if (!Said && Notes >= 8 && NearCam(C)) { Said = true; Tell("organ1", "Шарманщик играет вальс, дети пляшут"); }   // «К домам впервые пришёл шарманщик»
            }
            else { f.RotX = 0; if (U > Until) { End(); return; } }
            double s = Math.Sin(Face), c = Math.Cos(Face), ox = px + s * .16, oz = pz + c * .16, oy = land.StandY(ox, oz), crank = Rep < 3 ? U / (BEAT * 3) * 6.283 : 0, m = Reduced ? 0 : 1;
            Box.Add(M4.Yxz(ox, oy, oz, 0, Face, 0)); Crank.Add(M4.Yxz(ox - c * .106, oy + .265, oz + s * .106, -crank, Face, 0));
            Parrot.Add(M4.Yxz(ox + c * .045, oy + .344 + Beat * .012 * m, oz - s * .045, -Beat * .25 * m, Face + .3, 0, 1.4)); if (U > 70) End();
        }

        // ogPose: the k-th child by his side, hopping to the waltz, now and then with a twirl; u: since it came
        public void Dance(int slot, double u, double t, double cx, double cz, out double x, out double z, out double rot, out double hop)
        {
            int k = slot % 4; double a = Face + (k % 2 != 0 ? -1 : 1) * (1.05 + (k >> 1) * .6), m = Reduced ? .4 : 1, v = (u + k * .9) % 5; x = cx + Math.Sin(a) * .5; z = cz + Math.Cos(a) * .5;
            rot = Math.Atan2(-Math.Sin(a), -Math.Cos(a)) + (v > 4 ? (v - 4) * 6.283 : Math.Sin(t * 2.2 + k) * .4 * m); hop = Math.Abs(Math.Sin(t * Math.PI / BEAT / 1.5 + k)) * .06 * m;
        }
    }
}
