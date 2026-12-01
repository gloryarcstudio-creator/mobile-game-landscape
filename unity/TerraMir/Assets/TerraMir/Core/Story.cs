// The storyteller's bench (step U67), the prototype's storyFolk and the reader's part of updateStory without its sound:
// a resident (one at a time, 24..32 s) sits on the bench reading aloud, leaning over the book and swaying a little, and
// turns a page every 5 s; a lamp on the bench is lit in the evening. The children who sit on the rug to listen, and the
// story told when they do, come with the children. The place is in Core/Folk.
using System;

namespace TerraMir.Core
{
    public sealed class Story
    {
        public const double PAGE = 5;
        public int Pages;                                // stPages: pages turned
        readonly Folk folk;

        public Story(Folk folk)
        {
            this.folk = folk;
            folk.StoryFolk = StoryFolk;
        }

        // storyFolk(f, dt, t)
        public void StoryFolk(Folk.Person f, double dt, double t)
        {
            double pt = f.StT; f.StT += dt;
            if (Math.Floor(pt / PAGE) != Math.Floor(f.StT / PAGE)) Pages++;
            f.RotX = .08; f.RotZ = Math.Sin(t * .7 + f.Ph) * .04;
        }

        // who reads on the bench on cell c
        public Folk.Person Reader(int c) => folk.People.Find(o => o.Rest && o.Story && o.RestC == c);

        // how far the page is turned over: in the last .6 s of each 5, over half a second
        public static double Flip(double stT)
        {
            double v = stT % PAGE;
            return v > 4.4 ? Math.Min(1, (v - 4.4) / .5) : 0;
        }

        // the bench's lamp burns once the evening has come
        public static bool Lit(double eve) => eve > .45;
    }
}
