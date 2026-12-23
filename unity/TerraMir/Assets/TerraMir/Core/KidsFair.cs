// Step U674: the children's games in turn. The prototype's kidTryPlay asks its games always in the same order, each with a chance of
// three in ten, so soap bubbles, nets, the rope and hopscotch take most of the time, the thirty games after them are almost never
// played, and the playground decorations, asked last of all, hardly ever have a child on them. With Fair on, a child that wants to play
//   - goes to the school's lessons as before;
//   - half of the time joins a game that is going on, if one has room for it;
//   - else, four times in ten, goes to a playground decoration, the kind that waited longest first;
//   - else tries the games, the one that waited longest first, at most TRIES of them a time (each looks for its own place and weather).
// The order is random at first. Without Fair (the tests against the page) nothing here is asked and no number is drawn.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Kids
    {
        public bool Fair;                       // LandView sets it
        public const int TRIES = 5, TOY_STEPS = 24;
        sealed class Game { public int Pk; public Func<bool> Has; public Func<Kid, bool> Try; public double Last; }
        List<Game> games;
        readonly Dictionary<int, double> toyLast = new Dictionary<int, double>();   // when a decoration's kind was last played on or tried

        void MakeGames()
        {
            games = new List<Game>();
            void A(int pk, Func<bool> has, Func<Kid, bool> go) => games.Add(new Game { Pk = pk, Has = has, Try = go, Last = -1000 * R() - 1 });
            A(PK_POTATO, () => Fire != null && Fire.Room, Bake); A(PK_PUDDLE, () => Puddles != null && Puddles.List.Count > 0, Puddle);
            A(PK_BUBBLE, () => Bubbles != null, Bubble); A(PK_HOP, () => Hops != null, Hop); A(PK_CREAM, () => IceCream != null, Cream);
            A(PK_NET, () => Nets != null, Net); A(PK_ROPE, () => Nets != null, Rope); A(PK_LEAP, () => Leapfrog, Leap);
            A(PK_HOOP, () => RollHoops, Hoop); A(PK_TOP, () => Tops != null, Top); A(PK_PLANE, () => PaperPlanes, Plane);
            A(PK_BALL, () => Balls, Ball); A(PK_TAG, () => PlayTag, Tag); A(PK_BLIND, () => PlayBlind, Blind);
            A(PK_PUPPET, () => Puppets != null, Puppet); A(Folk.T_STORY, () => StoryWalk, StoryBench); A(PK_HIDE, () => PlayHide, Hide);
            A(PK_PAPER, () => Papers != null, Paper); A(PK_SACK, () => PlaySack, Sack); A(PK_MOR, () => PlayMor, Mor); A(PK_REZ, () => PlayRez, Rez);
            A(PK_KAR, () => PlayKar, Kar); A(PK_RUC, () => PlayRuc, Ruc); A(PK_GUS, () => PlayGus, Gus); A(PK_TEL, () => PlayTel, Tel);
            A(PK_SHT, () => PlaySht, Sht); A(PK_CEP, () => PlayCep, Cep); A(PK_UDO, () => PlayUdo, Udo); A(PK_KOSH, () => PlayKosh, Kosh);
            A(PK_LAP, () => PlayLap, Lap); A(PK_GRL, () => PlayGrl, Grl); A(PK_ZAY, () => PlayZay, Zay); A(PK_LUZ, () => Rainy != null, Luz);
            A(PK_VYB, () => PlayVyb, Vyb); A(PK_MEL, () => PlayMel, Mel); A(PK_HUT, () => PlayHut, Hut); A(PK_LSH, () => PlayLsh, Lsh);
            A(PK_WHB, () => PlayWhb, Whb); A(PK_CHZ, () => PlayChz, Chz); A(PK_BRZ, () => PlayBrz, Brz); A(PK_TDP, () => PlayTdp, Tdp);
            A(PK_CASTLE, () => PlayCastle, Castle); A(PK_SKIP, () => PlaySkip, Skip); A(PK_KITE, () => PlayKite, Kite);
        }

        // how many children play it or are on their way
        int Playing(int pk)
        {
            int n = 0;
            foreach (var o in List) if (o.B != null && o.Ok && o.Pk == pk && (o.St == "play" || o.St == "walk" && o.Next == "play")) n++;
            return n;
        }

        bool TryFair(Kid h)
        {
            if (games == null) MakeGames();
            if (School != null && School.Time && R() < .75 && GoSchool(h)) return true;
            if (R() < .5)
                foreach (var g in games)
                {
                    int n = Playing(g.Pk);
                    if (n > 0 && (!KID_CAP.TryGetValue(g.Pk, out int cap) || n < cap) && g.Has() && g.Try(h)) { g.Last = Now; return true; }
                }
            if (R() < .4 && Toys(h)) return true;
            games.Sort((a, b) => a.Last.CompareTo(b.Last));
            int left = TRIES;
            foreach (var g in games.ToArray())
            {
                if (!g.Has()) continue;
                bool went = g.Try(h); g.Last = Now + (went ? R() * 60 : R() * 5);
                if (went) return true;
                if (--left == 0) break;
            }
            return Toys(h);
        }

        // a playground decoration with room not far away: the kind that waited longest, then the next one
        bool Toys(Kid h)
        {
            var kinds = new List<int>();
            for (int c = 0; c < land.N; c++)
            {
                if (!Toy(land.Obj[c])) continue;
                int pk = PlayKind(c); if (pk == 0 || kinds.Contains(pk)) continue;
                if (Math.Abs(c % land.W + .5 - h.X) + Math.Abs(c / land.W + .5 - h.Z) <= TOY_STEPS && At(c, h) < KID_CAP[pk]) kinds.Add(pk);
            }
            if (kinds.Count == 0) return false;
            foreach (int pk in kinds) if (!toyLast.ContainsKey(pk)) toyLast[pk] = -1000 * R() - 1;
            kinds.Sort((a, b) => toyLast[a].CompareTo(toyLast[b]));
            for (int k = 0; k < kinds.Count && k < 2; k++)
            {
                int pk = kinds[k]; toyLast[pk] = Now;
                if (!Go(h, x => PlayKind(x) == pk && At(x, h) < KID_CAP[pk], "play", TOY_STEPS)) continue;
                h.Play = h.Path.Count > 0 ? h.Path[h.Path.Count - 1] : CellAt(h.X, h.Z); h.Pk = pk;
                return true;
            }
            return false;
        }
    }
}
