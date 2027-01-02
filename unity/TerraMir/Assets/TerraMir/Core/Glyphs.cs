// The little pictures on the buttons (step U730): a coin, a shovel, an axe, a hammer. Each is a few shapes in a square of 24 (y down), drawn at the size in which it is shown, so that it is
// sharp on every screen. What is of "ink" takes the colour of the button's words; the rest has colours of its own and a thin dark rim, which stands out on paper and on a pressed button alike.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public static class Glyphs
    {
        // disc colour x y r | ring colour width x y r [from to: degrees, clockwise from the right] | line colour width x y x y … | poly colour round x y x y …
        static readonly Dictionary<string, string> ART = new Dictionary<string, string>
        {
            ["camera"] = "poly dark 1.6 2.6 7.6 7.4 7.6 9 4.4 15 4.4 16.6 7.6 21.4 7.6 21.4 19.6 2.6 19.6 | disc white 12 13.4 5.2 | disc glass 12 13.4 4 | disc dark 12 13.4 1.9 | disc white 13.4 12 1 | disc gold 18.8 10.2 1.1",
            ["apple"] = "disc red 8.9 14.6 6.3 | disc red 15.1 14.6 6.3 | disc red 12 16.6 5 | line wood 1.9 12 10.4 12.6 7 14.2 4 | poly green .4 13 7.6 15.6 4.8 19.4 4 18.2 7.4 15.6 8.8 | disc white 7.4 12.2 1.5",      // step U1221: an apple, a heart, a horseshoe
            ["heart"] = "poly red 1.6 12 20.8 5.4 14.8 3 11.2 3 7.8 5 5 8.2 4.6 10.6 5.8 12 8 13.4 5.8 15.8 4.6 19 5 21 7.8 21 11.2 18.6 14.8 | disc white 7.6 8.6 1.5",
            ["horseshoe"] = "ring dark 5.8 12 11 6.6 128 412 | ring gold 4 12 11 6.6 128 412 | disc dark 5.9 13.4 .8 | disc dark 6.6 7.8 .8 | disc dark 12 5.2 .8 | disc dark 17.4 7.8 .8 | disc dark 18.1 13.4 .8",
            ["paw"] = "poly wood 2.4 12 12.2 16.6 16 15.8 19.4 12 18.4 8.2 19.4 7.4 16 | disc wood 5 11.6 2.3 | disc wood 9.4 6.6 2.5 | disc wood 14.6 6.6 2.5 | disc wood 19 11.6 2.3",
            ["feel"] = "poly dark 1.6 7.4 3.4 16.6 3.4 16.6 20.6 7.4 20.6 | poly glass .4 9 5.8 15 5.8 15 17 9 17 | disc white 12 19 .9 | line ink 1.9 4.2 8.4 3 10.2 4.2 12 3 13.8 4.2 15.6 | line ink 1.9 19.8 8.4 21 10.2 19.8 12 21 13.8 19.8 15.6",
            ["large"] = "line ink 2.6 2.6 19.6 8.6 4.6 14.6 19.6 | line ink 2.2 4.9 14.2 12.3 14.2 | line teal 2 15.6 19.6 18.6 11.6 21.6 19.6 | line teal 1.7 16.7 16.9 20.5 16.9",
            ["news"] = "poly gold 1.2 12.0 3.2 14.5 9.1 20.9 9.7 16.1 13.9 17.5 20.2 12.0 16.9 6.5 20.2 7.9 13.9 3.1 9.7 9.5 9.1 | disc light 9.8 11 1.2",
            ["shutter"] = "disc dark 12 12 10.4 | disc white 12 12 9.4 | disc teal 12 12 7.6 | disc glass 12 12 6 | disc white 9.8 9.6 1.7",
            ["keep"] = "line ink 2.5 12 3 12 11 | poly ink .3 12 16.4 6.8 10.4 17.2 10.4 | line ink 2.5 4 15 4 20.4 20 20.4 20 15",
            ["moon"] = "poly gold 1 15.4 3 10.2 3.6 6 6.8 4 12 6 17.2 10.2 20.4 15.4 21 19 19.4 15.4 18.4 12.6 15.6 11.6 12 12.6 8.4 15.4 5.6 19 4.6 | disc light 18.6 11 1.3 | disc light 15.6 9 .9",
            ["wide"] = "poly dark 1.2 1.8 6.4 22.2 6.4 22.2 17.6 1.8 17.6 | poly glass .4 3.6 8.2 20.4 8.2 20.4 15.8 3.6 15.8 | poly green .3 3.8 15.6 9.2 10.8 13.4 14.2 16 11.4 20.2 15.6",
            ["card"] = "poly cream 1.2 1.8 4.4 22.2 4.4 22.2 19.6 1.8 19.6 | poly teal .4 3.8 6.4 20.2 6.4 20.2 14 3.8 14 | poly green .3 4 13.8 9 9.6 12.8 13.8 | line wood 1.3 4.4 16.9 12.4 16.9 | poly red .3 16.4 12.4 20.4 12.4 20.4 17.6 16.4 17.6",
            ["square"] = "poly dark 1.2 4.2 4.2 19.8 4.2 19.8 19.8 4.2 19.8 | poly glass .4 6 6 18 6 18 18 6 18 | poly green .3 6.2 17.8 10.6 11.8 13.6 15.6 15.6 13.6 17.8 17.8 | disc gold 15 9 1.7",
            ["tall"] = "poly dark 1.2 6.6 1.8 17.4 1.8 17.4 22.2 6.6 22.2 | poly glass .4 8.2 4 15.8 4 15.8 20 8.2 20 | poly green .3 8.4 19.8 11.4 13.6 15.6 19.8 | disc gold 13.4 8 1.5",
            ["gift"] = "poly red .8 3.6 11.4 20.4 11.4 20.4 21 3.6 21 | poly red .8 2.4 7.4 21.6 7.4 21.6 11.4 2.4 11.4 | line gold 3 12 7.4 12 21 | ring gold 2 8.8 5 2.4 | ring gold 2 15.2 5 2.4",
            ["coin"] = "disc rim 12 12 9.6 | disc gold 12 12 8.2 | ring rim 1.2 12 12 5.4 | line pale 1.5 9.2 9.4 11.4 7.8",
            ["people"] = "poly teal 2 9.4 20 10.4 14.6 13 12.6 18.4 12.6 21 14.6 21.6 20 | disc skin 15.7 8 3.5 | poly red 2 2.4 20.6 3.2 15.6 5.4 13.8 10.6 13.8 12.8 15.6 13.6 20.6 | disc skin 8 9.4 3.7",
            ["amber"] = "poly amber 1 12 2.6 18.6 8.6 17.2 17.4 12 21.4 6.8 17.4 5.4 8.6 | poly light .4 12 4.6 12 12 7.4 9.4 | poly deep .4 12 12 16.4 9.6 15.4 16.4 12 19",
            ["menu"] = "line ink 2.6 5 7 19 7 | line ink 2.6 5 12 19 12 | line ink 2.6 5 17 19 17",
            ["look"] = "line wood 3.6 15.4 15.4 20 20 | disc glass 10 10 6.4 | ring gold 2.2 10 10 6.4 | line white 1.5 6.8 9.6 8 7.4 9.8 6.6",
            ["land"] = "line wood 2.4 19.4 4.6 9.6 14.4 | line wood 2.4 17.2 2.6 21.4 6.8 | poly steel 1.4 11.4 10.6 13.4 12.6 10.4 18.2 3.6 20.4 5.8 13.6 | line pale 1.2 7 14.6 10.8 12",
            ["clear"] = "line wood 2.7 7 21 14.2 3.6 | poly steel .7 11.6 5.2 16.6 5.6 20.2 2.8 21.8 8.4 20 14.4 16.4 10.8 10.2 9.6 | line pale 1.3 20 4.8 20.8 8.6 19.6 12.4",
            ["build"] = "line wood 3 5 20 13.6 10.2 | poly steel 1 7.6 6.6 11 3 20.6 10.4 17.2 14.6 | line pale 1.3 11.4 4.8 18.6 10.4",
            ["left"] = "ring ink 2.4 12.4 12.6 6.8 -50 205 | poly ink .3 3.2 4.2 11.2 6.4 5.4 12.2",
            ["right"] = "ring ink 2.4 11.6 12.6 6.8 -25 230 | poly ink .3 20.8 4.2 12.8 6.4 18.6 12.2",
            // step U907: the view along the ground with its hills, and the one from above
            ["beam"] = "poly gold .5 11.4 6.8 22.4 2.6 22.4 12.4 11.4 8.8 | poly red 1 4.2 21.4 5.8 11 11.2 11 12.8 21.4 | line pale 2 5.4 16.2 11.6 16.2 | disc gold 8.5 7.8 2.5 | line ink 1.8 4.6 11 12.4 11 | poly ink .8 4.8 5.8 8.5 2.2 12.2 5.8",      // step U1277: a lighthouse with its ray
            ["horizon"] = "disc gold 16.8 7.4 2.9 | poly green 1.2 2.4 17.4 9 7.6 13 13.2 15.4 10.6 21.6 17.4 | line ink 2.2 2.6 20.6 21.4 20.6",
            ["above"] = "poly green 1.2 12 9.6 22 14.8 12 20.6 2 14.8 | poly ink .3 12 12.6 7.6 7.4 16.4 7.4 | line ink 2.4 12 2.2 12 8",
            ["pause"] = "line ink 3.2 8.6 5.8 8.6 18.2 | line ink 3.2 15.4 5.8 15.4 18.2",      // step U1232: and a fish, a cane with its float
            ["fish"] = "poly teal 1 2.6 12 6 8.6 10.4 7.2 14.6 8.4 17.6 10.8 21.6 7.2 20.6 12 21.6 16.8 17.6 13.2 14.6 15.6 10.4 16.8 6 15.4 | poly gold .5 8.6 7.4 11.6 4.2 14.6 8.2 | disc white 6.9 11.2 1.6 | disc dark 6.6 11.2 .9 | line pale 1.2 10.4 9.4 11.6 12 10.4 14.6",
            ["pot"] = "poly red 1.2 8.4 3.8 15.6 3.8 14.6 7.4 18.4 11.8 17.8 17 14.8 20.6 9.2 20.6 6.2 17 5.6 11.8 9.4 7.4 | line cream 1.5 6.4 12.2 17.6 12.2 | line cream .9 6.8 15.4 17.2 15.4",
            ["kiln"] = "poly amber 1 12.4 2.6 16.8 8.6 18.4 14.2 16.2 19.4 12 21.4 7.8 19.4 5.6 14.4 8.4 9.8 9.8 12 | poly gold .8 12.2 10.8 14.8 14.8 14 18.4 12 19.6 10 18.4 9.4 15.2",
            ["angle"] = "line wood 2.2 3.4 20.8 15.8 3.8 | line ink 1.1 15.8 3.8 19 7 19 13 | disc white 19 16.6 2 | disc red 19 14.8 2 | ring ink 1.5 8 17.8 1.7",
            ["prev"] = "line ink 3 14.8 5.4 8.4 12 | line ink 3 8.4 12 14.8 18.6",
            ["next"] = "line ink 3 9.2 5.4 15.6 12 | line ink 3 15.6 12 9.2 18.6",
            ["dice"] = "poly cream .9 4 4 20 4 20 20 4 20 | disc ink 8.4 8.4 1.6 | disc ink 15.6 8.4 1.6 | disc ink 12 12 1.6 | disc ink 8.4 15.6 1.6 | disc ink 15.6 15.6 1.6",
            ["undo"] = "ring ink 2.4 12.4 14 5.6 -90 90 | line ink 2.4 8 8.4 12.4 8.4 | line ink 2.4 9 19.6 12.4 19.6 | poly ink .3 3 8.4 9 4 9 12.8",
            ["pull"] = "poly soil 1 2.6 13.4 21.4 13.4 21.4 20.4 2.6 20.4 | poly glass 1 14 12 22 12 22 21 14 21 | line green 2.6 3.4 13.4 13 13.4 | line ink 2.4 5 6.4 15 6.4 | poly ink .3 21 6.4 14.6 1.8 14.6 11",
            ["up"] = "poly soil 1 3 15 21 15 21 21 3 21 | line green 2.6 4 15 20 15 | line ink 2.6 12 11.4 12 7 | poly ink .3 12 1.8 7 7.6 17 7.6",
            ["down"] = "poly soil 1 3 15 21 15 21 21 3 21 | line green 2.6 4 15 20 15 | line ink 2.6 12 2.6 12 7 | poly ink .3 12 12.2 7 6.4 17 6.4",
            ["brush1"] = "poly pale .8 3 3 21 3 21 21 3 21 | poly green .8 8.6 8.6 15.4 8.6 15.4 15.4 8.6 15.4",
            ["brush3"] = "poly green .8 3 3 8.4 3 8.4 8.4 3 8.4 | poly green .8 9.3 3 14.7 3 14.7 8.4 9.3 8.4 | poly green .8 15.6 3 21 3 21 8.4 15.6 8.4 | poly green .8 3 9.3 8.4 9.3 8.4 14.7 3 14.7 | poly green .8 9.3 9.3 14.7 9.3 14.7 14.7 9.3 14.7 | poly green .8 15.6 9.3 21 9.3 21 14.7 15.6 14.7 | poly green .8 3 15.6 8.4 15.6 8.4 21 3 21 | poly green .8 9.3 15.6 14.7 15.6 14.7 21 9.3 21 | poly green .8 15.6 15.6 21 15.6 21 21 15.6 21",
            ["home"] = "poly cream .4 5.4 11 18.6 11 18.6 20.6 5.4 20.6 | poly wood .3 10 14.4 14 14.4 14 20.6 10 20.6 | poly red .8 2.6 12 12 3.4 21.4 12",
            ["work"] = "disc wood 12 7.2 5.2 | disc cream 12 7.2 3.8 | ring wood 1 12 7.2 1.8 | disc wood 6.6 16.4 5.2 | disc cream 6.6 16.4 3.8 | ring wood 1 6.6 16.4 1.8 | disc wood 17.4 16.4 5.2 | disc cream 17.4 16.4 3.8 | ring wood 1 17.4 16.4 1.8",
            ["town"] = "poly cream .4 7.4 9.6 16.6 9.6 17.4 20.8 6.6 20.8 | poly glass .3 10.4 12.4 13.6 12.4 13.6 15.8 10.4 15.8 | poly blue .6 5.6 10.4 12 5 18.4 10.4 | line wood 1.2 12 6 12 1.8 | poly red .2 12.4 1.8 17 3.2 12.4 4.8",
            ["paths"] = "line wood 2.4 7.6 20.6 7.6 13 | disc green 7.6 8.6 5.4 | poly pale .8 13 20.8 15.2 12.4 18.4 12.4 21.6 20.8 | line wood 1 15 17.4 19.8 17.4 | line wood 1 15.8 14.6 18.8 14.6",
            ["eye"] = "poly white 1.6 2.6 12 7 7.4 12 5.8 17 7.4 21.4 12 17 16.6 12 18.2 7 16.6 | disc teal 12 12 4.4 | disc dark 12 12 2.1 | disc white 13.6 10.4 1",
            ["sound"] = "poly gold .8 3.4 9 7.4 9 12.6 4.6 12.6 19.4 7.4 15 3.4 15 | ring ink 1.9 12 12 5 -48 48 | ring ink 1.9 12 12 8.8 -48 48",
            ["music"] = "line ink 1.9 9.4 17.4 9.4 5.6 19 3.6 19 15.4 | line ink 2.6 9.6 7 18.8 5 | disc ink 7 17.6 2.9 | disc ink 16.6 15.6 2.9",
            ["dusk"] = "poly red 1 4.8 14.6 5.4 11 8 8.2 12 7.2 16 8.2 18.6 11 19.2 14.6 | poly gold .4 6.8 14.2 7.6 11.8 9.4 10.2 12 9.5 14.6 10.2 16.4 11.8 17.2 14.2 | line gold 2 12 1.8 12 4.4 | line gold 2 3.6 5.6 5.4 7.4 | line gold 2 20.4 5.6 18.6 7.4 | line teal 2 2.4 17.4 21.6 17.4 | line teal 2 6.4 21 17.6 21",      // step U904
            ["pour"] = "ring green 1.8 15.6 9.6 4.4 | poly green 1.2 8.6 9.4 19.2 9.4 20 20.6 7.8 20.6 | line green 2.2 8.4 17 3.6 10 | line wood 2.2 2 11.4 5.4 8.6 | line cream 1.3 8.6 13.2 19.4 13.2 | disc blue 2.4 14.6 1.2 | disc blue 1.8 18.6 1.1 | disc blue 4.9 17 1.1",
            ["rise"] = "line ink 2.8 12 20.5 12 5 | line ink 2.8 5.5 11.2 12 4.6 18.5 11.2",
            ["sink"] = "line ink 2.8 12 3.5 12 19 | line ink 2.8 5.5 12.8 12 19.4 18.5 12.8",
            ["balloon"] = "disc red 12 8.8 7.8 | poly red 1 5.4 12.4 18.6 12.4 14.2 17.8 9.8 17.8 | poly cream .6 10.2 1.6 13.8 1.6 15 9 13.6 17.8 10.4 17.8 9 9 | line gold 1.5 9.6 17.8 14.4 17.8 | line wood .9 9.9 18 10.2 20 | line wood .9 14.1 18 13.8 20 | poly wood .9 9.5 19.8 14.5 19.8 13.8 22.8 10.2 22.8",
            ["flame"] = "poly amber 1.6 12.6 2.4 16.8 8.6 18.4 14 15.8 19.6 12 21.2 8.2 19.6 5.6 14.4 7.4 9 9.8 10.8 | poly gold 1 12.2 11 14.8 14.8 13.8 18.4 12 19.6 10 18.4 9.4 15",
            ["kite"] = "line cream 1.4 12 17 9 19.4 13 21.4 8.6 23 | poly red .8 15.2 1.2 21.4 8.8 12 18.4 7.4 6.6 | poly cream .6 15.2 1.2 21.4 8.8 13.9 9.6 | poly cream .6 12 18.4 7.4 6.6 13.9 9.6 | line wood 1.1 15.2 1.2 12 18.4 | line wood 1.1 7.4 6.6 21.4 8.8 | disc gold 9 19.4 1.3 | disc blue 13 21.4 1.3",
            ["posy"] = "line green 2 12 20 7.4 9.4 | line green 2 12 20 12 8 | line green 2 12 20 16.8 9.4 | poly cream 1 7.6 13.4 16.4 13.4 13.6 21.6 10.4 21.6 | line red 1.6 9.2 17 14.8 17 | disc red 6.4 8 3.3 | disc gold 6.4 8 1.2 | disc pink 17.6 8 3.3 | disc gold 17.6 8 1.2 | disc blue 12 5.2 3.3 | disc gold 12 5.2 1.2",
            ["leaf"] = "poly green 1.2 6 18.4 4 12.8 6 7.4 11.2 4.2 20.2 3.4 20.4 11.6 17.2 17.2 11.8 19.8 | line pale 1.4 6.4 17.8 11.2 12.4 16.6 7.4 | line wood 2 3 21.4 6.4 17.8",
            ["sun"] = "line gold 2 12 1.8 12 22.2 | line gold 2 1.8 12 22.2 12 | line gold 2 4.8 4.8 19.2 19.2 | line gold 2 19.2 4.8 4.8 19.2 | disc paper 12 12 7.2 | disc gold 12 12 5.4",
            ["pin"] = "poly red .4 6.4 11.6 17.6 11.6 12 21.8 | disc red 12 8.6 6 | disc white 12 8.6 2.5",
            ["bell"] = "disc rim 12 19.2 2.2 | poly gold 1.4 4.4 18 6.6 14.4 7.2 8.4 9.8 5 14.2 5 16.8 8.4 17.4 14.4 19.6 18 | line rim 1.6 5.4 17.6 18.6 17.6 | disc gold 12 3.8 1.5",
            ["screen"] = "poly dark 1.6 2.6 4.4 21.4 4.4 21.4 17.4 2.6 17.4 | poly glass .6 4.6 6.4 19.4 6.4 19.4 15.4 4.6 15.4 | poly green .3 4.8 15.4 9.6 9.6 13 13.4 15 11.6 19.2 15.4 | line dark 2 8.6 20.4 15.4 20.4",
            // step U840: a switch and its two states, help, a letter, the game carried to another phone
            ["on"] = "line teal 11 7 12 17 12 | disc white 17 12 4.3", ["off"] = "line sand 11 7 12 17 12 | disc white 7 12 4.3",
            ["help"] = "disc teal 12 12 9.8 | ring white 2.3 12 9.3 3.2 180 415 | line white 2.3 13.7 12 12 13.2 12 14.2 | disc white 12 17.7 1.4",
            ["chart"] = "poly cream 1 2.4 5.6 8.8 3.2 15.2 5.6 21.6 3.2 21.6 18.4 15.2 20.8 8.8 18.4 2.4 20.8 | poly glass .4 3.6 11.6 8.8 9.4 15.2 12 20.4 10 20.4 17.4 15.2 19.4 8.8 17 3.6 19 | line wood 1.1 8.8 3.6 8.8 18 | line wood 1.1 15.2 6 15.2 20.4 | poly green .8 4.6 8.2 7.4 7 7.2 10.6 4.8 12 | poly green .8 16.8 13 19.4 12 19.2 15.4 17.2 16 | line red 1.9 10.4 7.6 13.4 10.6 | line red 1.9 13.4 7.6 10.4 10.6",      // step U1258: a folded sea chart
            ["none"] = "ring ink 2 12 12 7.4 | line ink 2 6.9 17.1 17.1 6.9",
            ["spade"] = "line wood 2.3 18 5.2 10.4 13.6 | line wood 2.3 15.4 3.2 20.4 7.4 | poly steel 1.2 13 14.6 9.2 11.4 4.8 14.8 3.4 20.8 9.4 19.4",      // step U1259: a spade, the cross of a hoard, a chest, a swan for the bow
            ["cross"] = "line red 3.6 5 5.4 19 18.6 | line red 3.6 18.6 5 5.4 19",
            ["chest"] = "poly deep 1.4 3.2 10.2 4.2 6.4 7 4.4 17 4.4 19.8 6.4 20.8 10.2 | poly wood 1.2 3.2 11.4 20.8 11.4 20.8 19.8 3.2 19.8 | line amber 1.7 3.2 10.8 20.8 10.8 | poly gold .8 10 9 14 9 14 14.2 10 14.2",
            ["swan"] = "poly cream 1.6 8.4 13 14 11.4 21 8.6 19 16.4 13.6 18.4 9 17.2 | line cream 2.9 7.4 5.8 9.6 5.2 10.6 7.8 9.2 11.2 9.2 15 | line amber 2 6.8 6.2 4 7.4 | disc ink 8.8 5.9 .7 | line wood 2.2 3.4 21 20.6 21",
            ["race"] = "line wood 2.3 6.4 2.8 6.4 19 | poly red .6 7.6 3.4 20.8 7.5 7.6 11.8 | poly cream .5 7.6 6.2 14.2 7.6 7.6 9.1 | line glass 2.5 2.8 20.2 7.4 18.4 12 20.2 16.6 18.4 21.2 20.2",      // step U1257: a pennant over the water
            ["plate"] = "poly wood 1.6 2.2 6 21.8 6 21.8 18 2.2 18 | poly cream .5 4.2 8 19.8 8 19.8 16 4.2 16 | line teal 1.7 6.4 14.7 8.7 9.3 11 14.7 | line teal 1.3 7.4 12.9 10 12.9 | line teal 1.7 13.6 9.3 13.6 14.7 | line teal 1.7 17.6 9.3 17.6 14.7 | line teal 1.5 13.6 12 17.6 12",      // step U1256: a board with a name
            ["letter"] = "poly cream 1 3 6 21 6 21 18.8 3 18.8 | line wood 1.5 3.8 7 12 13.6 20.2 7 | disc red 12 14 2.7",
            ["carry"] = "poly dark 1.4 3.4 3.4 11.6 3.4 11.6 20.6 3.4 20.6 | poly glass .4 5 5.6 10 5.6 10 17.4 5 17.4 | line ink 2.4 12.6 12 17.6 12 | poly ink .3 22 12 16.6 7.8 16.6 16.2",
            // step U731: what things cost, and the tools of roads and decorations
            ["wood"] = "poly wood 1.4 7 7.4 18 7.4 18 16.6 7 16.6 | disc wood 18 12 5.2 | line bark 1.1 12.6 9.6 19 9.6 | line bark 1.1 13.6 13.8 18 13.8 | disc cream 7.2 12 5.2 | ring wood 1.1 7.2 12 2.7",
            ["planks"] = "poly plank .8 5.4 3.8 21 3.8 18.6 8 3 8 | poly plank .8 5.4 9.9 21 9.9 18.6 14.1 3 14.1 | poly plank .8 5.4 16 21 16 18.6 20.2 3 20.2 | line wood .9 8 6.4 13 6.4 | line wood .9 11 12.4 16 12.4 | line wood .9 7 18.4 12 18.4",
            ["stone"] = "poly rock 1.6 3.2 18.4 4.6 11 10.2 5.8 17 7.4 20.8 13.4 20 18.8 | poly chalk .6 5.8 11.6 10.6 7.2 16 8.6 12.6 12 | line chalk 1.1 12.6 12.4 14.4 17.6",
            ["food"] = "disc red 8.8 13.8 6 | disc red 15.2 13.8 6 | disc red 12 16 5.4 | line bark 1.8 12 9.4 13 4.4 | poly green .8 13.4 6.6 16.4 3.4 20.4 3.6 17.6 7 | line pink 1.5 6 13 7.8 10.6",
            ["bread"] = "poly gold 3.4 5.4 15.6 6.4 11.4 12 9.6 17.6 11.4 18.6 15.6 12 17 | line cream 1.7 8 10.6 9.4 13.6 | line cream 1.7 11.6 9.4 12.8 12.8 | line cream 1.7 15.2 9.8 16.2 13 | line wood 1.6 3.6 20.4 20.4 20.4",      // step U1224: a loaf, a blackboard
            ["board"] = "poly wood 1.4 2.6 4.4 21.4 4.4 21.4 17.6 2.6 17.6 | poly dark .4 4.6 6.4 19.4 6.4 19.4 15.6 4.6 15.6 | line white 1.4 6.8 13.4 8.6 8.6 10.4 13.4 | line gold 1.4 12.6 9.2 17.2 9.2 | line white 1.4 12.6 12.8 16 12.8 | line wood 1.6 7 18.6 5.8 21.4 | line wood 1.6 17 18.6 18.2 21.4",
            ["furn"] = "line wood 2.2 6.4 2.8 6.4 21 | line wood 2.2 6.4 13.4 17.6 13.4 | line wood 2.2 17.4 13.4 17.4 21 | poly plank .8 5.4 4.4 8.6 4.4 8.6 10.6 5.4 10.6 | poly red .8 7.4 11.2 18.4 11.2 18.4 13.6 7.4 13.6",
            ["cloth"] = "poly cream 1 5.4 5.4 18.6 5.4 18.6 20.6 5.4 20.6 | poly teal .4 5.4 9 18.6 9 18.6 12 5.4 12 | poly red .4 5.4 14.6 18.6 14.6 18.6 16.4 5.4 16.4 | line wood 2.4 3 4.6 21 4.6",
            ["seal"] = "poly blue .6 7.6 13 4.8 21.6 9 19.8 11.6 21.8 12.6 13 | poly blue .6 16.4 13 19.2 21.6 15 19.8 12.4 21.8 11.4 13 | disc red 12 9.6 7.2 | ring wine 1.3 12 9.6 4.6 | disc wine 12 9.6 1.7",
            ["clock"] = "disc dark 12 12 9.4 | disc white 12 12 7.2 | line dark 1.8 12 7.2 12 12.2 | line dark 1.8 12 12.2 15.4 14",
            ["path"] = "poly green 1.4 3.4 3.4 20.6 3.4 20.6 20.6 3.4 20.6 | line pale 4.6 7.4 18.4 8.6 13.6 14.6 11 16.4 5.6",
            ["bridge"] = "line glass 3 4 20 20 20 | ring wood 3 12 24.4 11.4 217 323 | ring wood 1.4 12 18.4 11.4 217 323 | line wood 1.6 4 10.6 4 17.6 | line wood 1.6 12 7 12 13 | line wood 1.6 20 10.6 20 17.6",
            ["stair"] = "poly plank .8 3 20.6 3 16.2 7.6 16.2 7.6 12 12.2 12 12.2 7.8 16.8 7.8 16.8 3.6 21 3.6 21 20.6 | line wood 1.4 3 16 7.4 16 | line wood 1.4 7.8 11.8 12 11.8 | line wood 1.4 12.4 7.6 16.6 7.6 | line wood 1.4 17 3.4 21 3.4",
            ["decor"] = "line green 1.8 12 9 12 15 | disc pink 12 4.4 2.9 | disc pink 8 7.4 2.9 | disc pink 9.6 11.8 2.9 | disc pink 14.4 11.8 2.9 | disc pink 16 7.4 2.9 | disc gold 12 8.2 2.7 | poly red .8 6.4 15.4 17.6 15.4 16 21.4 8 21.4",
            ["move"] = "line ink 2.4 12 6 12 18 | line ink 2.4 6 12 18 12 | poly ink .3 12 1.6 7.8 6.6 16.2 6.6 | poly ink .3 12 22.4 7.8 17.4 16.2 17.4 | poly ink .3 1.6 12 6.6 7.8 6.6 16.2 | poly ink .3 22.4 12 17.4 7.8 17.4 16.2",
            ["rub"] = "poly pink .9 13.6 3 21 10.4 13.2 18.2 5.8 10.8 | poly cream .9 5.8 10.8 13.2 18.2 10.6 20.4 7.6 20.4 3.2 16 3.2 13.4 | line ink 1.8 11 21.4 21 21.4",
            ["brush"] = "line wood 3.2 20.6 3.4 14 10 | line steel 5.4 14 10 12 12 | poly teal .8 8.4 11 13 15.6 10.6 18.8 7.2 20.8 2.6 21.4 3.2 16.8 5.2 13.4",
            ["rec"] = "disc red 12 12 7.6", ["stop"] = "poly ink 1.4 6.4 6.4 17.6 6.4 17.6 17.6 6.4 17.6", ["bin"] = "poly steel 1 6.2 8.4 17.8 8.4 16.5 20.6 7.5 20.6 | line ink 2.2 4.8 6.8 19.2 6.8 | line ink 2 9.6 4.2 14.4 4.2",      // step U1245: a tune of one's own is kept, or goes
            ["tick"] = "line ink 2.9 5 12.8 10 17.8 19.4 7", ["play"] = "poly ink .9 7.6 5 19 12 7.6 19",      // step U1244: a tune that was played, one that waits
            ["again"] = "ring ink 2.4 12 12.4 7 -10 280 | poly ink .3 20.6 5.4 20.8 13.4 14 9.6",
            // step U793: a boat, and the banners of the lands with the signs that Core/Jubilee hangs before the hall (0: the home bay)
            ["boat"] = "poly white .6 12.8 2.6 12.8 14 21 14 | poly cream .6 10.8 5 10.8 14 4.6 14 | line wood 1.4 11.8 1.8 11.8 16 | poly red .8 2.4 15.6 21.6 15.6 18 21.2 6 21.2 | line cream 1.1 4.2 17.4 19.8 17.4",
            ["land0"] = "line wood 2.2 4 3.2 20 3.2 | poly flag0 .6 5.6 3.8 18.4 3.8 18.4 21.2 12 17.8 5.6 21.2 | poly white .2 8.9 14.8 15.1 14.8 15.1 10.3 8.9 10.3 | poly wood .2 11 14.8 13 14.8 13 12.1 11 12.1 | poly red .6 7.2 10.6 12 6.4 16.8 10.6",
            ["land1"] = "line wood 2.2 4 3.2 20 3.2 | poly flag1 .6 5.6 3.8 18.4 3.8 18.4 21.2 12 17.8 5.6 21.2 | poly cream .2 12 5.8 12.9 7.8 14.8 6.7 14.4 8.9 16.5 9.1 15 10.6 16.5 12.1 14.4 12.3 14.8 14.5 12.9 13.4 12 15.4 11.1 13.4 9.2 14.5 9.6 12.3 7.5 12.1 9 10.6 7.5 9.1 9.6 8.9 9.2 6.7 11.1 7.8",
            ["land2"] = "line wood 2.2 4 3.2 20 3.2 | poly flag2 .6 5.6 3.8 18.4 3.8 18.4 21.2 12 17.8 5.6 21.2 | poly white .2 12 13.9 14.4 8.8 17 13.9 | poly cream .2 7.2 13.9 10.9 6.4 14.3 13.9",
            ["land3"] = "line wood 2.2 4 3.2 20 3.2 | poly flag3 .6 5.6 3.8 18.4 3.8 18.4 21.2 12 17.8 5.6 21.2 | poly cream .2 11.5 16.6 11.5 14.7 8.6 14.7 11 12.4 9.3 12.4 11.3 10.1 10 10.1 12 6.1 14 10.1 12.7 10.1 14.7 12.4 13 12.4 15.4 14.7 12.5 14.7 12.5 16.6",
            ["land4"] = "line wood 2.2 4 3.2 20 3.2 | poly flag4 .6 5.6 3.8 18.4 3.8 18.4 21.2 12 17.8 5.6 21.2 | poly gold .2 12 5.4 13.3 8.8 16.9 9 14.1 11.3 15 14.8 12 12.8 9 14.8 9.9 11.3 7.1 9 10.7 8.8",
            ["land5"] = "line wood 2.2 4 3.2 20 3.2 | poly flag5 .6 5.6 3.8 18.4 3.8 18.4 21.2 12 17.8 5.6 21.2 | line cream 1.5 7.5 7.9 8.6 7 9.8 7.7 10.9 8.7 12 8.3 13.1 7.2 14.2 7.3 15.4 8.5 16.5 8.6 | line cream 1.5 7.5 9.9 8.6 10 9.8 11.2 10.9 11.3 12 10.2 13.1 9.8 14.2 10.8 15.4 11.5 16.5 10.6 | line cream 1.5 7.5 12.5 8.6 13.6 9.8 14.2 10.9 13.3 12 12.4 13.1 13.2 14.2 14.2 15.4 13.7 16.5 12.6",
            ["land6"] = "line wood 2.2 4 3.2 20 3.2 | poly flag6 .6 5.6 3.8 18.4 3.8 18.4 21.2 12 17.8 5.6 21.2 | line white 1.8 7 11.1 8.5 8.8 10.2 8.7 12 10.9 13.8 8.7 15.5 8.8 17 11.1 | poly white .2 11.2 10.3 12.8 10.3 12.5 12.9 11.5 12.9",
            ["land7"] = "line wood 2.2 4 3.2 20 3.2 | poly flag7 .6 5.6 3.8 18.4 3.8 18.4 21.2 12 17.8 5.6 21.2 | poly cream .2 7.4 15.1 10.5 10.1 13.5 10.1 16.6 15.1 | poly gold .2 10.9 9.5 10.6 7.6 11.5 8.2 12.1 5.4 12.9 7.9 13.3 7.5 13.1 9.5",
            ["land8"] = "line wood 2.2 4 3.2 20 3.2 | poly flag8 .6 5.6 3.8 18.4 3.8 18.4 21.2 12 17.8 5.6 21.2 | poly cream .2 12 14.8 6 11.7 5.9 9.8 7.8 9.5 7.9 9.4 8.6 7.7 10.4 8.2 10.6 8.2 12 6.9 13.4 8.2 13.6 8.2 15.4 7.7 16.1 9.4 16.2 9.5 18.1 9.8 18 11.7 | line flag8 .7 12 14.3 8.2 9.9 | line flag8 .7 12 14.3 10.6 8.7 | line flag8 .7 12 14.3 13.4 8.7 | line flag8 .7 12 14.3 15.8 9.9",
        };
        static readonly Dictionary<string, uint> PAINT = new Dictionary<string, uint>
        {
            ["gold"] = 0xffc83c, ["sand"] = 0xc9bb9b, ["rim"] = 0xb87814, ["pale"] = 0xf4ecd2, ["skin"] = 0xf2bf94, ["teal"] = 0x2f8f94, ["red"] = 0xd9523a, ["amber"] = 0xf59a1c, ["light"] = 0xffd27a, ["deep"] = 0xc96a0c, ["wood"] = 0x9a5f2c, ["glass"] = 0xbfe6f2, ["white"] = 0xffffff,
            ["steel"] = 0xa9b9c2, ["soil"] = 0xb5763f, ["green"] = 0x67b83c, ["cream"] = 0xf6e3b4, ["blue"] = 0x2f7fa8, ["dark"] = 0x35484e, ["paper"] = 0xfffbf2, ["bark"] = 0x6e4220, ["plank"] = 0xdda862, ["rock"] = 0x929a9c, ["chalk"] = 0xccd2d2, ["pink"] = 0xf598b2, ["wine"] = 0xa22e22,
            ["flag0"] = 0x4a8f8a, ["flag1"] = 0xf19e39, ["flag2"] = 0x6f95c8, ["flag3"] = 0x3f9e61, ["flag4"] = 0xce4b50, ["flag5"] = 0x27aeb5, ["flag6"] = 0x7fb3d6, ["flag7"] = 0xae458c, ["flag8"] = 0xf08f7c,
        };
        public static readonly int Ink = 0x21403f, Bright = 0xffffff;      // the words on paper and on a pressed button
        const double RIM = .75; const uint EDGE = 0x3a2f22;
        public static IEnumerable<string> Names => ART.Keys;

        sealed class Shape { public char Kind; public uint Paint; public bool Own; public double Wide, From, To; public double[] At; }
        static readonly Dictionary<string, List<Shape>> read = new Dictionary<string, List<Shape>>();
        static List<Shape> Read(string name) { if (read.TryGetValue(name, out var l)) return l; return read[name] = ART.TryGetValue(name, out string art) ? Parse(art) : new List<Shape>(); }
        static List<Shape> Parse(string art)
        {
            var l = new List<Shape>();
                foreach (var part in art.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var w = part.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); if (w.Length < 5) continue; var n = new double[w.Length - 2]; for (int k = 0; k < n.Length; k++) n[k] = double.Parse(w[k + 2], CultureInfo.InvariantCulture);
                    var s = new Shape { Kind = w[0][0], Own = w[1] != "ink", From = 0, To = 360 }; if (s.Own) s.Paint = PAINT[w[1]];
                    if (s.Kind == 'd') { s.At = new[] { n[0], n[1] }; s.Wide = n[2]; } else if (s.Kind == 'r') { s.Wide = n[0]; s.At = new[] { n[1], n[2], n[3] }; if (n.Length > 5) { s.From = n[4]; s.To = n[5]; } } else { s.Wide = n[0]; s.At = new double[n.Length - 1]; Array.Copy(n, 1, s.At, 0, s.At.Length); }
                    l.Add(s);
                }
            return l;
        }

        static double Cut(double x, double y, double ax, double ay, double bx, double by) { double ux = bx - ax, uy = by - ay, l = ux * ux + uy * uy, t = l < 1e-12 ? 0 : Math.Max(0, Math.Min(1, ((x - ax) * ux + (y - ay) * uy) / l)), dx = x - ax - ux * t, dy = y - ay - uy * t; return Math.Sqrt(dx * dx + dy * dy); }
        // how far a point is outside the shape (less than nothing: inside)
        static double Far(Shape s, double x, double y)
        {
            var p = s.At; if (s.Kind == 'd') return Math.Sqrt((x - p[0]) * (x - p[0]) + (y - p[1]) * (y - p[1])) - s.Wide;
            if (s.Kind == 'r')
            {
                double dx = x - p[0], dy = y - p[1], a = Math.Atan2(dy, dx) * 180 / Math.PI, mid = (s.From + s.To) / 2, off = Math.Abs(((a - mid) % 360 + 540) % 360 - 180); if (off <= (s.To - s.From) / 2) return Math.Abs(Math.Sqrt(dx * dx + dy * dy) - p[2]) - s.Wide / 2;
                double end = 1e9; foreach (double e in new[] { s.From, s.To }) { double ex = p[0] + p[2] * Math.Cos(e * Math.PI / 180), ey = p[1] + p[2] * Math.Sin(e * Math.PI / 180); end = Math.Min(end, Math.Sqrt((x - ex) * (x - ex) + (y - ey) * (y - ey))); } return end - s.Wide / 2;
            }
            double far = 1e9; if (s.Kind == 'l') { for (int k = 0; k + 3 < p.Length; k += 2) far = Math.Min(far, Cut(x, y, p[k], p[k + 1], p[k + 2], p[k + 3])); return far - s.Wide / 2; }
            bool inside = false; for (int k = 0, j = p.Length - 2; k < p.Length; j = k, k += 2) { far = Math.Min(far, Cut(x, y, p[k], p[k + 1], p[j], p[j + 1])); if (p[k + 1] > y != p[j + 1] > y && x < (p[j] - p[k]) * (y - p[k + 1]) / (p[j + 1] - p[k + 1]) + p[k]) inside = !inside; } return inside ? -far : far;
        }

        // n × n points of four bytes (red, green, blue, how much is covered), the lowest row first, as Texture2D wants them; ink: 0xRRGGBB. null: there is no such picture
        public static byte[] Draw(string name, int n, int ink) => Paint(Read(name), n, ink);
        public static byte[] Paint(string art, int n, int ink) => Paint(Parse(art), n, ink);      // step U1123: a picture of somebody else's, written the same way
        static byte[] Paint(List<Shape> l, int n, int ink)
        {
            if (l.Count == 0 || n < 1) return null; var o = new byte[n * n * 4]; double unit = 24.0 / n;
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                double x = (i + .5) * unit, y = (n - 1 - j + .5) * unit, r = 0, g = 0, b = 0, a = 0, rim = 1e9; void On(uint c, double k) { if (k <= 0) return; double left = a * (1 - k), all = k + left; r = ((c >> 16 & 255) * k + r * left) / all; g = ((c >> 8 & 255) * k + g * left) / all; b = ((c & 255) * k + b * left) / all; a = all; }
                foreach (var s in l) if (s.Own) rim = Math.Min(rim, Far(s, x, y) - (s.Kind == 'p' ? s.Wide * .5 : 0)); if (rim < 1e9) On(EDGE, .62 * Math.Max(0, Math.Min(1, .5 - (rim - RIM) / unit)));
                foreach (var s in l) On(s.Own ? s.Paint : (uint)ink, Math.Max(0, Math.Min(1, .5 - (Far(s, x, y) - (s.Kind == 'p' ? s.Wide * .5 : 0)) / unit)));
                int at = (j * n + i) * 4; o[at] = (byte)Math.Round(r); o[at + 1] = (byte)Math.Round(g); o[at + 2] = (byte)Math.Round(b); o[at + 3] = (byte)Math.Round(a * 255);
            }
            return o;
        }
    }
}
