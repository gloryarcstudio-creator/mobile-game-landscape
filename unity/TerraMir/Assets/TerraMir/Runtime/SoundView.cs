// The game's sounds (step U628): Core/Sound decides, Core/Synth makes the waves, this plays them. The animals of the earlier steps, whose tones were kept
// but went nowhere, are given their voice here. In the campaign the tunes of Core/Songbook are played by Core/Ensemble (step U925). The menu has a switch for all sound and one for the music (kept in PlayerPrefs, both on at first).
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class SoundView : MonoBehaviour
    {
        const string SOUND = "TerraMir.Sound", MUSIC = "TerraMir.Music", FEEL = "TerraMir.Feel", STEP = "TerraMir.Loud.";
        public LandView View;
        public Sound Sounds { get; private set; }
        public static SoundView Now { get; private set; }   // the one that plays; null before the start
        volatile Synth synth; volatile Ensemble band, bells; volatile Ambience wild; volatile Throats throats; volatile Purrsound purrs; volatile bool on; float tuneAt = -99, tuneK, heardAt; AudioSource source; int called; readonly System.Collections.Generic.HashSet<string> callers = new System.Collections.Generic.HashSet<string>();
        int cells; bool musicOn, feels;

        public bool On { get => on; set { on = value; PlayerPrefs.SetInt(SOUND, value ? 1 : 0); PlayerPrefs.Save(); } }
        public bool Music { get => musicOn; set { musicOn = value; PlayerPrefs.SetInt(MUSIC, value ? 1 : 0); PlayerPrefs.Save(); if (Sounds != null) Sounds.NextBar = 0; } }
        public bool Feels { get => feels; set { feels = value; PlayerPrefs.SetInt(FEEL, value ? 1 : 0); PlayerPrefs.Save(); } }      // step U844: the phone answers the finger

        // Step U929: the music, the valley's own voices (with its animals) and what answers the finger and the work, each as loud as the player likes it: 0 … Sound.LEVELS
        public enum Part { Music, Nature, Effects }
        readonly int[] steps = { Core.Sound.LEVELS, Core.Sound.LEVELS, Core.Sound.LEVELS };
        public bool Mixes => band != null;
        public int Step(Part p) => p == Part.Music && !musicOn ? 0 : steps[(int)p];
        public void Step(Part p, int to)
        {
            to = Mathf.Clamp(to, 0, Core.Sound.LEVELS); if (p == Part.Music) { if (to > 0 != musicOn) Music = to > 0; if (to == 0) return; } steps[(int)p] = to; PlayerPrefs.SetInt(STEP + p, to); PlayerPrefs.Save();
        }

        void Start()
        {
            for (int k = 0; k < steps.Length; k++) steps[k] = Mathf.Clamp(PlayerPrefs.GetInt(STEP + (Part)k, Core.Sound.LEVELS), 0, Core.Sound.LEVELS);
            on = PlayerPrefs.GetInt(SOUND, 1) != 0; musicOn = PlayerPrefs.GetInt(MUSIC, 1) != 0; feels = PlayerPrefs.GetInt(FEEL, 1) != 0;
            if (FindAnyObjectByType<AudioListener>() == null && Camera.main != null) Camera.main.gameObject.AddComponent<AudioListener>();
            var made = new Synth(AudioSettings.outputSampleRate > 0 ? AudioSettings.outputSampleRate : 48000);
            Sounds = new Sound(View.Land, View.Lands)
            {
                Now = () => made.Now, Eve = () => EveningView.Eve, WeatherK = () => View.Weather.K, Raining = () => View.Weather.IsRain, MusicOn = () => on && musicOn,
                CamX = () => View.Tables.CamX, CamZ = () => View.Tables.CamZ, CamDist = () => View.Tables.CamDist, Tone = Play, Note = made.Note,
                Felt = f => { if (feels && Phone.Feels) Phone.Push(f); }
            };
            synth = made; Voices(View); Events(); Now = this;
            int rate = (int)made.Rate; var silence = AudioClip.Create("Silence", rate, 1, rate, false); silence.SetData(new float[rate], 0);   // something to play under the filter below
            source = GetComponent<AudioSource>(); source.playOnAwake = false; source.spatialBlend = 0; source.loop = true; source.clip = silence; source.Play();
        }

        // step U925: the players come when the campaign's look is there. The page's sounds were so soft that a phone hardly gave them: with the players all of them are louder
        const float LOUDER = 2.4f, SIGNS = 1.7f;
        void Players()
        {
            if (band != null || View.Land.ArtRevision < 455) return; var made = new Ensemble(synth.Rate, (int)(System.DateTime.Now.Ticks & 0xffffff)); synth.Gain = LOUDER;
            Sounds.Songs = new Minstrel((int)(System.DateTime.Now.Ticks & 0xffffff))
            {
                Now = () => made.Now, Send = p => made.Send(p), Hush = made.Hush,
                For = () => View.Folk.FestT > 0 ? SongFor.Feast : View.Weather.IsRain && View.Weather.K > .4 ? SongFor.Rain : EveningView.Eve > .45 ? SongFor.Evening : SongFor.Day
            };
            var signs = new Ensemble(synth.Rate, 927) { Level = SIGNS }; Sounds.Ring = p => { p.At += signs.Now; if (on) signs.Send(p); }; bells = signs; band = made;      // step U927: what the game says to the finger, on the same instruments but not with the switch of the music
            // step U926: and the valley has its own voice
            Sounds.Nature = new Ambience(synth.Rate, (int)(System.DateTime.Now.Ticks & 0xffffff)); Sounds.Side = (x, z) => { var c = Camera.main; return c == null ? 0 : Vector3.Dot(c.transform.right, (LandView.ToWorld(x, 0, z) - LandView.ToWorld(0, 0, 0)).normalized); }; wild = Sounds.Nature; throats = new Throats(synth.Rate, (int)(System.DateTime.Now.Ticks & 0xffffff));
        }
        // for the rehearsal, where nobody listens: what the audio thread has played by now, and what ten seconds of the liveliest song with all the valley's voices cost here
        public string Heard()
        {
            int rate = AudioSettings.outputSampleRate; var e = new Ensemble(rate > 0 ? rate : 48000, 1); var w = new Ambience(e.Rate, 1) { Surf = 1, Leaves = 1, Wind = 1, Rain = 1, Crickets = 1, Birds = 1 };
            foreach (var p in Minstrel.Arrange(Songbook.ALL[6], new System.Random(1)).Notes) if (p.At >= 20 && p.At < 30) { var q = p; q.At -= 20; e.Send(q); }
            var cow = new Throats(e.Rate, 1); foreach (string call in Throats.Names) cow.Say(call, 1, .5); var part = new float[2048]; float top = 0; bool whole = true; var watch = System.Diagnostics.Stopwatch.StartNew(); while (e.Now < 10) { System.Array.Clear(part, 0, part.Length); e.Render(part, 2); w.Render(part, 2); cow.Render(part, 2); foreach (float x in part) { if (float.IsNaN(x)) whole = false; else if (x > top) top = x; else if (-x > top) top = -x; } }
            string told = "sound: " + rate + " samples a second, " + (band != null ? band.Now.ToString("0") : "no") + " s of music played, song " + (Sounds?.Songs?.Song?.Name ?? "none") + "; ten seconds took " + watch.Elapsed.TotalMilliseconds.ToString("0") + " ms, the loudest " + top.ToString("0.00") + "; " + called + " calls of animals, " + (feet?.Steps ?? 0) + " footsteps, " + (talk?.Said ?? 0) + " words between neighbours: " + string.Join(", ", callers);
            if (!whole || top < .05f || top >= 1) Debug.LogError(told); return told;
        }

        // Step U928: the tones of a scene in which an animal calls; with the campaign's look its voice is that of Core/Throats, softer from high above
        System.Action<double, double, double, string, double, double> Animal(object scene)
        {
            string name = scene?.GetType().Name; if (name == null || !Cries.Has(name)) return Play; var cries = new Cries(name); System.Action<string, double, double, double> say = (voice, high, loud, after) => { var w = throats; if (w != null && on) { w.Say(voice, high, loud * Mathf.Clamp((70 - (float)View.Tables.CamDist) / 40, .3f, 1), 0, after); called++; callers.Add(name + " " + voice); } };
            return (f, dur, vol, type, to, delay) => { if (throats == null || !cries.Takes(f, vol, type, delay, Time.time, say)) Play(f, dur, vol, type, to, delay); };
        }

        // Step U927: a resident who plays near the view does so on an instrument of their own, the louder the nearer one looks, and the players fall silent for as long. From afar it is the other way round.
        System.Action<double, double, double, string, double, double> Tune(Instrument by, float up, Instrument low = Instrument.Bass) => (f, dur, vol, type, to, delay) =>
        {
            var b = bells; if (b == null || to > 0 && to != f) { Play(f, dur, vol, type, to, delay); return; } float near = Mathf.Clamp01((26 - (float)View.Tables.CamDist) / 10); if (near <= 0) return; tuneAt = Time.time; tuneK = near;
            if (on) b.Send(new Played { By = f < 160 ? low : by, F = f, At = b.Now + .02 + delay, Long = System.Math.Max(.12, dur), Loud = Mathf.Clamp((float)vol * up * near, .02f, 1) });
        };

        // step U846: the work and the things near the view (Core/Bustle)
        Homely homely; int numbers = -1; float within; Bustle bustle; Footfalls feet; SmallTalk talk; CameraRig rig; FolkView people;
        void Around()
        {
            if (bustle == null)
            {
                if (View.Land.ArtRevision < 455) return; people = FindFirstObjectByType<FolkView>();
                bustle = new Bustle(View.Folk, View.Land, View.Lands, View.Sites) { Tone = Play, Rustle = Hiss, CamX = () => View.Tables.CamX, CamZ = () => View.Tables.CamZ, CamDist = () => View.Tables.CamDist, Men = () => people != null ? people.AtOldPlaces : null, Pits = () => View.FirePits?.K, Stream = () => View.Brook != null && View.Brook.Shown ? View.Brook.Pts : null };
            }
            if (feet == null)      // step U931: what they walk on
            {
                rig = FindFirstObjectByType<CameraRig>(); feet = new Footfalls(View.Land, () => View.Folk.People, () => View.Kids?.List) { Tone = Play, Rustle = Hiss, CamX = () => View.Tables.CamX, CamZ = () => View.Tables.CamZ, CamDist = () => rig != null && rig.Walk != null ? rig.Walk.Dist : View.Tables.CamDist };
            }
            if (talk == null && people != null)      // step U936: what they say to each other
            {
                talk = new SmallTalk(() => View.Folk.People) { Say = (voice, high, loud, after) => { var w = throats; if (w != null && on) w.Say(voice, high, loud, 0, after); }, Speaks = k => people.Manners.Speaks(k), With = k => people.Manners.With(k), CamX = () => View.Tables.CamX, CamZ = () => View.Tables.CamZ, CamDist = feet.CamDist };
            }
            // step U1188: within a house one hears the house, and the valley only from outside
            within = Mathf.MoveTowards(within, View.AtHome != null ? 1 : 0, Time.deltaTime * 1.2f); if (within > .5f && View.AtHome != null && on) { homely ??= new Homely { Tone = Play, Rustle = Hiss, Say = (voice, high, loud) => throats?.Say(voice, high, loud), Ring = Ring, Own = Owntune }; homely.Update(Mathf.Min(Time.deltaTime, .1f), View.AtHome); }
            // step U1194: in the people's hall the game's music is what is played on its stage
            if (Sounds.Songs != null) { var show = View.AtHome?.Show; Sounds.Songs.Held = show != null || Solo; if (show == null) numbers = -1; else if (show.Is == HouseLife.Scene.Playing && numbers != show.Played) { numbers = show.Played; if (Sounds.MusicOn()) Sounds.Songs.Perform(Songbook.CONCERT[show.Act]); } }
            if (on) { talk?.Update(Time.time); bustle.Update(Mathf.Min(Time.deltaTime, .1f), Time.time); feet.Update(Mathf.Min(Time.deltaTime, .1f), Time.time); }
        }

        void OnDestroy() { if (Now == this) Now = null; }

        // step U874 (Core/Calls): the voice of what has been touched
        public void Call(string key) { if (Calls.Of(key, out string voice, out double high)) Voice(voice, high); }
        public void Purr(float level) { if (synth == null || purrs == null && level <= 0) return; (purrs ??= new Purrsound(synth.Rate)).Level = Mathf.Clamp01(level); purrs.Gain = synth.Gain; }      // step U1275
        public void Voice(string voice, double high = 1) { var w = throats; if (w == null || !Throats.Has(voice)) Calls.Voice(voice, high, Play, Hiss); else if (on) w.Say(voice, high, .9); }
        public void Greet(int who, bool child) { var w = throats; if (w == null) Calls.Greet(who, child, Play); else if (on) w.Say(Throats.Greeting(who, child, out double high), high, .55); }      // step U933

        // step U1244: what the player plays on the table harp, and who goes along; At: seconds from now. As long as it lasts the game's own players are silent
        // step U1245: the traveller at the inn plays one of the player's own tunes; said once as long as the game runs
        bool fiddled; int fiddles; Owntune Owntune() { var all = View.Owns?.All; if (all == null || all.Count == 0) return null; var t = all[fiddles++ % all.Count]; if (!fiddled) { fiddled = true; FindFirstObjectByType<EarthTool>()?.Toast("Путник играет на скрипке вашу мелодию «" + t.Name + "»", false, 4); } return t; }
        public bool Solo; public void Ring(Played p) { if (!on) return; var b = bells; if (b == null) { if (p.By == Instrument.Gusli) Play(p.F, .5, .10 * p.Loud, "triangle", 0, p.At); return; } p.At += b.Now; b.Send(p); }

        void Play(double f, double dur, double vol, string type, double to, double delay) { if (on) synth?.Tone(f, dur, vol, type, to, delay); }
        public void Hiss(double f, double to, double dur, double vol, double q) { if (on) synth?.Hiss(f, to, dur, vol, q); }

        // what the residents and the player do
        void Events()
        {
            View.Works.Dug += (k, gift) => Sounds.Ok(); View.Folk.Gained += (f, what, n) => Sounds.Coin(); View.Sites.Finished += b => Sounds.Done();
            View.Folk.Journal.Toast += msg => Sounds.Done(); View.Folk.Journal.GoalReached += msg => Sounds.Hello(); View.Folk.Journal.Finished += Sounds.Hello; View.Wishes.Asked += Sounds.Hello; View.Wishes.Thanked += Sounds.Done; View.Discovery.Toast += msg => Sounds.Found(); View.Folk.Fanfare += Sounds.Fanfare;
            View.Bridges.Toast += (msg, bad) => { if (!bad) Sounds.Pop(); }; View.Stairs.Toast += (msg, bad) => { if (!bad) Sounds.Pop(); }; View.Ship.Toast += (msg, bad) => { if (!bad) Sounds.Hello(); };
        }

        void Voices(LandView v)
        {
            System.Action<double, double, double, string, double, double> t = Play; System.Func<object, System.Action<double, double, double, string, double>> five = s => { var six = Animal(s); return (f, dur, vol, type, to) => six(f, dur, vol, type, to, 0); };
            foreach (var s in v.Scenes) { s.Pressed = Sounds.Press; s.Tone = s is BrassBand ? Tune(Instrument.Reed, 34) : s is OrganGrinder ? Tune(Instrument.Reed, 38, Instrument.Reed) : s is ShepherdHorn ? Tune(Instrument.Flute, 45) : s is Kupala ? Tune(Instrument.Flute, 50) : s is Wedding ? Tune(Instrument.Celesta, 22) : Animal(s); s.Rustle = Hiss; if (s is ShellSeeker shell) shell.Sea = () => { if (on) synth?.Shell(); }; }   // the residents' scenes (step U629)
            if (v.HillWolf != null) v.HillWolf.Howl = vol => { var w = throats; if (!on) return; if (w != null) w.Say("Howl", .85, Cries.Loud(vol) * .8); else synth?.Howl(vol); };
            if (v.Thunderstorm != null) v.Thunderstorm.Thunder = vol => { if (on) synth?.Rumble(vol); };
            foreach (var a in new IVoiced[]   // the birds of the meadows, the woods and the water (step U630)
            {
                v.Nightingale, v.Lark, v.Oriole, v.Cuckoo, v.Blackbird, v.Owl, v.Roosters, v.Woodpecker, v.Kestrel, v.Nightjar, v.Cows, v.Hawk, v.Crows, v.Rooks, v.Jackdaws, v.Magpie, v.Fieldfares,
                v.Hoopoe, v.Kingfisher, v.Nuthatch, v.Lapwing, v.Pheasant, v.Terns, v.Osprey, v.Loon, v.Frogs, v.Grasshoppers, v.Swans,
                // the beasts, the ducks and the small scenes among them (step U631)
                v.Bear, v.Beaver, v.Boar, v.BoatRace, v.Balloon, v.Capercaillie, v.CatHunt, v.CatKittens, v.CatUpTree, v.Catfly, v.Chipmunk, v.Coots, v.Cormorant, v.Crabs, v.CrowFox,
                v.CuckooChick, v.DeerRut, v.DogHedgehog, v.DogSwim, v.Dolphins, v.DuckDabble, v.FarmPigs, v.FoxCubs, v.FrogTraveller, v.GoatKids, v.Goldeneye, v.Grebes, v.Grouse, v.Stable,
                // the other animals, the weather and the first of the residents' scenes (step U632)
                v.Hail, v.JayCache, v.LogTurtles, v.MagpieTease, v.Martins, v.Midges, v.Mobbing, v.MooseSwim, v.MushroomString, v.Otter, v.Owlets, v.PassingShower, v.Peacock, v.Pelicans, v.Pens,
                v.PinePollen, v.Puddling, v.Puffins, v.Raccoon, v.Roe, v.RoosterFight, v.Sandpipers, v.Sousliks, v.Sparrows, v.SquirrelTag, v.TreeHammock, v.Turkeys, v.Wagtail, v.Waterspout,
                v.Whale, v.Whirlwind, v.Whitecaps,
                // the residents' work, their games and music, the children's rides (step U633)
                v.Archery, v.BedWatering, v.Bittern, v.Bubbles, v.FirePits, v.FishRacks, v.Gazebo, v.Gorodki, v.IceCream, v.Inn, v.Kids, v.MarketDay, v.Nets, v.NHall, v.Pastimes, v.Puppets, v.Rides,
                v.RingToss, v.Rowing, v.Smithy, v.Stage, v.Story, v.Strides, v.Sweep, v.Tables, v.TightRope, v.Tops, v.Waterwheel, v.Weaving, v.Windmill, v.Workbench,
                // the dusk's birds and beasts, the southern shores, the raft and the moon in the shadow (step U635)
                v.Badger, v.Capybaras, v.Chafers, v.FlyingFish, v.Glider, v.Goldfinch, v.LogRaft, v.Lotuses, v.LunarEclipse, v.Lynx, v.Mantas, v.Notebook, v.Octopus, v.Rheas, v.Salute, v.SunShower, v.Surf, v.Swifts, v.Woodcock
            })
            {
                if (a == null) continue;
                a.Tone = a is Stage ? Tune(Instrument.Guitar, 42) : a is FirePits || a is NHall ? Tune(Instrument.Reed, 36, Instrument.Reed) : Animal(a);
                if (a is IHeard h) { h.Far = (x, z) => TerraMath.JsHypot(x - v.Tables.CamX, z - v.Tables.CamZ); h.Zoom = () => v.Tables.CamDist; }
                if (a is IRustling r) r.Rustle = Hiss;
            }
            if (v.Anteaters != null) v.Anteaters.Tone = t; if (v.ApiaryBees != null) v.ApiaryBees.Tone = t; if (v.Armadillos != null) v.Armadillos.Tone = t;
            if (v.Baobab != null) v.Baobab.Tone = t; if (v.Barracudas != null) v.Barracudas.Tone = t; if (v.BeeEaters != null) v.BeeEaters.Tone = t;
            if (v.Beekeeper != null) v.Beekeeper.Tone = t; if (v.BlackHeron != null) v.BlackHeron.Tone = t; if (v.Brood != null) v.Brood.Tone = Animal(v.Brood);
            if (v.BurrowingOwls != null) v.BurrowingOwls.Tone = t; if (v.Calf != null) v.Calf.Tone = Animal(v.Calf); if (v.Capuchins != null) v.Capuchins.Tone = t;
            if (v.Chimpanzees != null) v.Chimpanzees.Tone = t; if (v.Cicada != null) v.Cicada.Tone = t; if (v.Coatis != null) v.Coatis.Tone = t;
            if (v.CoconutCrab != null) v.CoconutCrab.Tone = t; if (v.DikDiks != null) v.DikDiks.Tone = t; if (v.Dipper != null) v.Dipper.Tone = t;
            if (v.Drongo != null) v.Drongo.Tone = t; if (v.Dugong != null) v.Dugong.Tone = t; if (v.EagleOwl != null) v.EagleOwl.Tone = Animal(v.EagleOwl);
            if (v.Eiders != null) v.Eiders.Tone = Animal(v.Eiders); if (v.Elephants != null) v.Elephants.Tone = Animal(v.Elephants); if (v.FiddlerCrabs != null) v.FiddlerCrabs.Tone = t;
            if (v.FishEagle != null) v.FishEagle.Tone = Animal(v.FishEagle); if (v.FlyingFoxes != null) v.FlyingFoxes.Tone = t;
            if (v.FrigateRobber != null) v.FrigateRobber.Tone = t; if (v.Frigatebirds != null) v.Frigatebirds.Tone = t;
            if (v.Galago != null) v.Galago.Tone = t; if (v.Gazelles != null) v.Gazelles.Tone = t; if (v.Geyser != null) v.Geyser.Tone = t;
            if (v.GiantClam != null) v.GiantClam.Tone = t; if (v.GobyShrimp != null) v.GobyShrimp.Tone = t; if (v.GreySeals != null) v.GreySeals.Tone = t;
            if (v.Guineafowl != null) v.Guineafowl.Tone = t; if (v.Harpy != null) v.Harpy.Tone = t; if (v.HillLightning != null) v.HillLightning.Tone = t;
            if (v.Hippo != null) v.Hippo.Tone = Animal(v.Hippo); if (v.Hornbill != null) v.Hornbill.Tone = t; if (v.Howlers != null) v.Howlers.Tone = Animal(v.Howlers);
            if (v.Hummingbirds != null) v.Hummingbirds.Tone = t; if (v.HumpheadWrasse != null) v.HumpheadWrasse.Tone = t;
            if (v.Hyenas != null) v.Hyenas.Tone = Animal(v.Hyenas); if (v.Hyraxes != null) v.Hyraxes.Tone = t; if (v.Ibises != null) v.Ibises.Tone = Animal(v.Ibises);
            if (v.Iguanas != null) v.Iguanas.Tone = t; if (v.Impalas != null) v.Impalas.Tone = Animal(v.Impalas); if (v.Jacanas != null) v.Jacanas.Tone = t;
            if (v.Jaguar != null) v.Jaguar.Tone = t; if (v.Klipspringers != null) v.Klipspringers.Tone = t; if (v.Kudu != null) v.Kudu.Tone = Animal(v.Kudu);
            if (v.Lambs != null) v.Lambs.Tone = Animal(v.Lambs); if (v.Leopard != null) v.Leopard.Tone = Animal(v.Leopard); if (v.Lioness != null) v.Lioness.Tone = Animal(v.Lioness);
            if (v.Lorikeets != null) v.Lorikeets.Tone = t; if (v.Lovebirds != null) v.Lovebirds.Tone = t; if (v.Macaws != null) v.Macaws.Tone = t;
            if (v.MantisShrimp != null) v.MantisShrimp.Tone = t; if (v.Meerkats != null) v.Meerkats.Tone = t; if (v.Mongooses != null) v.Mongooses.Tone = t;
            if (v.MorayEel != null) v.MorayEel.Tone = t; if (v.Mouflons != null) v.Mouflons.Tone = t; if (v.NicobarPigeons != null) v.NicobarPigeons.Tone = t;
            if (v.NileMonitor != null) v.NileMonitor.Tone = t; if (v.Orcas != null) v.Orcas.Tone = t; if (v.Oxpeckers != null) v.Oxpeckers.Tone = t;
            if (v.Pangolin != null) v.Pangolin.Tone = t; if (v.Parrotfish != null) v.Parrotfish.Tone = t; if (v.Penguins != null) v.Penguins.Tone = Animal(v.Penguins);
            if (v.Peregrines != null) v.Peregrines.Tone = Animal(v.Peregrines); if (v.PiedKingfisher != null) v.PiedKingfisher.Tone = t; if (v.Pikas != null) v.Pikas.Tone = t;
            if (v.PilotWhales != null) v.PilotWhales.Tone = t; if (v.Porcupine != null) v.Porcupine.Tone = t; if (v.RedDeer != null) v.RedDeer.Tone = Animal(v.RedDeer);
            if (v.ReefHeron != null) v.ReefHeron.Tone = t; if (v.RiverDolphins != null) v.RiverDolphins.Tone = t; if (v.Sailfish != null) v.Sailfish.Tone = t;
            if (v.SeabirdColony != null) v.SeabirdColony.Tone = Animal(v.SeabirdColony); if (v.SecretaryBird != null) v.SecretaryBird.Tone = t;
            if (v.Serval != null) v.Serval.Tone = t; if (v.SmokingHill != null) v.SmokingHill.Tone = t;
            if (v.SpinnerDolphins != null) v.SpinnerDolphins.Tone = t; if (v.Squid != null) v.Squid.Tone = t; if (v.Sunbirds != null) v.Sunbirds.Tone = t;
            if (v.Sunfish != null) v.Sunfish.Tone = t; if (v.Tapirs != null) v.Tapirs.Tone = t; if (v.Termites != null) v.Termites.Tone = t;
            if (v.Toucans != null) v.Toucans.Tone = Animal(v.Toucans); if (v.Triggerfish != null) v.Triggerfish.Tone = t; if (v.Tropicbirds != null) v.Tropicbirds.Tone = t;
            if (v.Turacos != null) v.Turacos.Tone = t; if (v.Vultures != null) v.Vultures.Tone = t; if (v.WarmSpring != null) v.WarmSpring.Tone = t;
            if (v.Warthogs != null) v.Warthogs.Tone = Animal(v.Warthogs); if (v.Weavers != null) v.Weavers.Tone = t; if (v.WhaleShark != null) v.WhaleShark.Tone = t;
            if (v.WildDogs != null) v.WildDogs.Tone = t; if (v.Zebras != null) v.Zebras.Tone = Animal(v.Zebras);
            if (v.BrookBear != null) v.BrookBear.Tone = five(v.BrookBear); if (v.Gannets != null) v.Gannets.Tone = five(v.Gannets);
            if (v.GuillemotChick != null) v.GuillemotChick.Tone = five(v.GuillemotChick); if (v.SeaOtters != null) v.SeaOtters.Tone = five(v.SeaOtters);
            if (v.Skua != null) v.Skua.Tone = five(v.Skua); if (v.Trout != null) v.Trout.Tone = five(v.Trout);
            if (v.Brook != null) v.Brook.Tone = (f, vol, to) => Play(f, .09, vol, "sine", to, 0);
            if (v.HareBox != null) v.HareBox.Tone = f => Play(f, .05, .005, "triangle", 110, 0);
        }

        void Update()
        {
            if (synth == null) return;
            Players(); Sounds.Update(Mathf.Min(Time.deltaTime, .1f)); if (wild == null) { synth.Wind = (float)Sounds.Wind; synth.Rain = (float)Sounds.Rain; synth.Sea = (float)Sounds.Sea; } else synth.Wind = synth.Rain = synth.Sea = 0; synth.Music = musicOn ? .8f : 0;
            if (band != null)
            {
                float nature = Core.Sound.Share(Step(Part.Nature)), effects = Core.Sound.Share(Step(Part.Effects)); band.Level = Core.Sound.Share(Step(Part.Music)) * (Time.time - tuneAt < 4 ? 1 - tuneK : 1); wild.Level = nature * (1 - .55f * within); throats.Level = nature; bells.Level = SIGNS * effects; synth.Gain = LOUDER * effects;
            }
            int now = View.Works.Op != null ? View.Works.Op.Cells.Count : 0; if (now > cells) Sounds.Cell(); cells = now;   // the ground rises or sinks under the finger
            if (Time.unscaledTime > heardAt + 2) { heardAt = Time.unscaledTime; if (source != null && !source.isPlaying) source.Play(); }      // step U925: headphones pulled out, or a call, may have stopped it
            Around();
        }

        // the audio thread asks for the next samples
        void OnAudioFilterRead(float[] data, int channels) { var s = synth; if (s != null && on) s.Render(data, channels); var b = band; if (b != null && on) b.Render(data, channels); b = bells; if (b != null && on) b.Render(data, channels); var w = wild; if (w != null && on) w.Render(data, channels); var c = throats; if (c != null && on) c.Render(data, channels); var p = purrs; if (p != null && on) p.Render(data, channels); }
    }
}
