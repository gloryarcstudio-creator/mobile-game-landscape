// Builds the stage 2 scene in code, so the project needs no hand-made scene: ground and sea, the camera rig,
// sun and sky light, trees, bushes, boulders, buildings and residents, the clouds over closed lands, and the land tools. Runs once when any scene starts playing.
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public static class Bootstrap
    {
        static Color Hex(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f);

        static bool hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            // «Начать мир заново» loads the scene again; this hook builds the new game then
            if (!hooked) { hooked = true; UnityEngine.SceneManagement.SceneManager.sceneLoaded += (s, m) => Boot(); }
            if (Object.FindFirstObjectByType<LandView>() != null) return;
            IslandQuality.Apply(); Forge.Begin(); Hands.Clear(); Paints.Begin();

            var sky = Hex(0xbfe7f8);                                   // BIOMES.meadow.sky (setBiome at start)
            var view = new GameObject("TerraMir").AddComponent<LandView>();
            if (!view.enabled) return;
            view.gameObject.AddComponent<HeadlandArt>();
            view.gameObject.AddComponent<HeadlandGarden>();

            var camGo = Camera.main != null ? Camera.main.gameObject : new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.GetComponent<Camera>();
            if (cam == null) cam = camGo.AddComponent<Camera>();   // not ??: Unity's missing components are not C# null
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = sky;
            var rig = camGo.GetComponent<CameraRig>();
            if (rig == null) rig = camGo.AddComponent<CameraRig>();
            rig.View = view;
            var w = view.World;
            if (w.camDist > 0) { rig.tx = w.camX; rig.tz = w.camZ; rig.yaw = w.camYaw; rig.pitch = w.camPitch; rig.dist = w.camDist; }
            rig.Apply(); rig.Homeward(); rig.Arrive();
            var look = camGo.AddComponent<IslandLook>();

            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) Object.Destroy(l.gameObject);
            // Light as in the prototype's new game (BIOMES.meadow): sun 0xfff2d7 at 2.27, hemisphere sky 0xffffff,
            // ground 0x8ca77c at 1.63, three.js r160 units without tone mapping. Lambert divides by pi, so the
            // values here are /pi; light intensity multiplies the linear colour, as in three.js.
            GraphicsSettings.lightsUseLinearIntensity = true;
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = Hex(0xfff2d7);
            sun.intensity = 2.27f / Mathf.PI;
            sun.shadows = LightShadows.Soft;
            sun.shadowBias = .025f;
            sun.shadowNormalBias = .18f;
            sun.shadowStrength = .78f;
            sun.transform.rotation = Quaternion.LookRotation(new Vector3(16, -30, 12));   // from (19,30,49) to (35,0,37), z mirrored
            Draws.Sun = sun.transform;
            Shader.SetGlobalVector("_HemiSky", (Vector4)(Hex(0xffffff).linear * (1.63f / Mathf.PI)));
            Shader.SetGlobalVector("_HemiGround", (Vector4)(Hex(0x8ca77c).linear * (1.63f / Mathf.PI)));
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;   // only for Unity's own shaders
            RenderSettings.ambientSkyColor = new Color(.72f, .72f, .72f);
            RenderSettings.ambientEquatorColor = new Color(.6f, .64f, .58f);
            RenderSettings.ambientGroundColor = new Color(.45f, .52f, .42f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = sky; RenderSettings.fogStartDistance = 75; RenderSettings.fogEndDistance = 170;
            IslandQuality.Apply();

            var flora = view.gameObject.AddComponent<FloraView>();
            flora.View = view;
            view.gameObject.AddComponent<HabitatView>().View = view;
            view.gameObject.AddComponent<LawnView>().View = view;               // step U739
            var decor = view.gameObject.AddComponent<DecorView>();   // step U42: the decorations
            decor.View = view;
            var henView = view.gameObject.AddComponent<HenView>();   // step U45: the hens by the farm
            henView.View = view; henView.Rig = rig;
            var houses = view.gameObject.AddComponent<BuildingView>();
            houses.View = view;
            var people = view.gameObject.AddComponent<FolkView>();
            people.View = view; view.gameObject.AddComponent<FolkMoves>().View = view;   // step U894
            var sites = view.gameObject.AddComponent<SiteView>();
            sites.View = view;

            var evening = view.gameObject.AddComponent<EveningView>();   // step U30: the calm evening every five minutes
            evening.View = view; evening.Sun = sun; evening.Cam = cam; evening.Rig = rig;
            view.gameObject.AddComponent<LamplightView>().View = view;   // step U792: the evening's lamps light what stands beside them
            view.gameObject.AddComponent<GlimmerView>().View = view;     // step U797: and are seen on the sea
            view.gameObject.AddComponent<VolcanoView>().View = view;     // step U972: the lava in the crater of the Warm land
            view.gameObject.AddComponent<NightLightsView>().View = view;   // step U689: the soft beams, the lanterns of the huts
            var fires = view.gameObject.AddComponent<FireView>();        // step U50: the fire pits in the evening
            fires.View = view; fires.Cam = cam;
            view.gameObject.AddComponent<AnswerView>().View = view;      // step U874: what is touched answers
            view.gameObject.AddComponent<DropletView>().View = view;     // step U729: clear drops and soft glints
            view.gameObject.AddComponent<RippleView>().View = view;      // step U742: waves in place of the hoops on the water
            view.gameObject.AddComponent<FlameView>().View = view;       // step U724: living flames in place of the cones
            var salute = view.gameObject.AddComponent<SaluteView>();     // step U636: the salute over the hall
            salute.View = view; salute.Cam = cam;
            var pastimes = view.gameObject.AddComponent<PastimeView>();  // step U51: the axes and the telescopes
            pastimes.View = view;
            var tables = view.gameObject.AddComponent<TableView>();      // step U52: the checkers and the samovar
            tables.View = view; tables.Rig = rig;
            var racks = view.gameObject.AddComponent<RackView>();        // step U53: the fish racks and the wind chimes
            racks.View = view;
            var crafts = view.gameObject.AddComponent<CraftView>();      // step U54: the pottery wheel and the spinning wheel
            crafts.View = view;
            var smithy = view.gameObject.AddComponent<SmithView>();      // step U55: the anvil and the grindstone
            smithy.View = view; smithy.Cam = cam;
            var bench = view.gameObject.AddComponent<WorkbenchView>();   // step U56: the workbench
            bench.View = view;
            var weave = view.gameObject.AddComponent<WeaveView>();      // step U57: the loom and the basket maker's bench
            weave.View = view;
            var sweep = view.gameObject.AddComponent<SweepView>();      // step U58: the well sweep and the drops
            sweep.View = view; sweep.Cam = cam;
            var archery = view.gameObject.AddComponent<ArcheryView>();  // step U59: the archery target
            archery.View = view;
            var studio = view.gameObject.AddComponent<StudioView>();    // step U61: the easel and the greenhouse
            studio.View = view;
            var stage = view.gameObject.AddComponent<StageView>();      // step U62: the balalaika, the gazebo's lantern
            stage.View = view;
            var gorodki = view.gameObject.AddComponent<GorodkiView>();  // step U63: gorodki
            gorodki.View = view;
            var puppets = view.gameObject.AddComponent<PuppetView>();   // step U64: the puppet theatre
            puppets.View = view;
            var icecart = view.gameObject.AddComponent<IceCartView>();  // step U104: the ice-cream cart
            icecart.View = view;
            var oven = view.gameObject.AddComponent<OvenView>();        // step U65: the outdoor oven
            oven.View = view;
            var smoke = view.gameObject.AddComponent<SmokeView>();      // step U65: smoke puffs
            smoke.View = view;
            var ovation = view.gameObject.AddComponent<OvationView>();  // step U1088: dust and golden stars round a building that is finished
            ovation.View = view; ovation.Rig = rig; ovation.Smoke = smoke; ovation.Sites = sites;
            var story = view.gameObject.AddComponent<StoryView>();      // step U67: the storyteller's bench
            story.View = view;
            var wheel = view.gameObject.AddComponent<WaterwheelView>(); // step U68: the water wheel
            wheel.View = view;
            var fishv = view.gameObject.AddComponent<FishView>();       // step U69: jumping fish, splash rings
            fishv.View = view;
            var kidv = view.gameObject.AddComponent<KidView>();         // step U72: the children
            kidv.View = view;
            var playv = view.gameObject.AddComponent<PlaygroundView>();   // step U74: the carousel's top, the seesaw's beam
            playv.View = view;
            var penv = view.gameObject.AddComponent<PenView>();             // step U75: the rabbits and the goat
            penv.View = view;
            var ridev = view.gameObject.AddComponent<RidesView>();         // step U76: the rocking horse, the swing boat
            ridev.View = view;
            view.gameObject.AddComponent<MistView>().View = view;         // step U919: the evening's mist over the water
            var stridev = view.gameObject.AddComponent<StridesView>();     // step U77: the giant strides' cap and ropes, the stilts
            stridev.View = view;
            var ringv = view.gameObject.AddComponent<RingTossView>();      // step U78: the rings
            ringv.View = view;
            var weatherv = view.gameObject.AddComponent<WeatherView>();   // step U79: rain and fog, the wind
            weatherv.View = view; weatherv.Rig = rig;
            var fogv = view.gameObject.AddComponent<FogView>(); fogv.View = view; fogv.Rig = rig;      // step U1135: the fog on the sea and the low terraces
            var umbv = view.gameObject.AddComponent<UmbrellaView>();      // step U80: the umbrellas
            umbv.View = view;
            var barrelv = view.gameObject.AddComponent<BarrelView>();     // step U81: the rain barrels
            barrelv.View = view;
            var rainbowv = view.gameObject.AddComponent<RainbowView>();   // step U82: the rainbow after the rain
            rainbowv.View = view; rainbowv.Rig = rig;
            var motesv = view.gameObject.AddComponent<MotesView>();       // step U940: pollen, dust, spores and snowflakes in the air
            motesv.View = view; motesv.Rig = rig;
            var puddlev = view.gameObject.AddComponent<PuddleView>();     // step U83: the puddles after the rain
            puddlev.View = view;
            var clodv = view.gameObject.AddComponent<ClodView>();         // step U83, U84: splashes and clods
            clodv.View = view;
            var shipv = view.gameObject.AddComponent<ShipView>();         // step U87: the shipyard's ship
            shipv.View = view;
            var innv = view.gameObject.AddComponent<InnView>();           // step U93: the travellers at the inn
            innv.View = view;
            var stbv = view.gameObject.AddComponent<StableView>();         // step U94: the stable's paddock horse
            stbv.View = view;
            var nhv = view.gameObject.AddComponent<NHallView>();          // step U96: the people's hall's flag and accordion player
            nhv.View = view;
            var rwv = view.gameObject.AddComponent<RowingView>();         // step U99: the boat station's rowing boats
            rwv.View = view;
            var bubv = view.gameObject.AddComponent<BubbleView>();        // step U102: the children's soap bubbles
            bubv.View = view;
            var hopv = view.gameObject.AddComponent<HopView>();           // step U103: the hopscotch chalk
            hopv.View = view;
            var netv = view.gameObject.AddComponent<NetView>();           // step U106: the butterfly nets
            netv.View = view;
            var zayv = view.gameObject.AddComponent<ZayView>();           // step U132: the sunbeam and the pocket mirror
            zayv.View = view;
            var melv = view.gameObject.AddComponent<MelView>();           // step U134: the chalk drawings on the paths
            melv.View = view;

            view.gameObject.AddComponent<SnapView>();                     // step U842: photographs of the valley
            view.gameObject.AddComponent<NotebookView>().View = view;     // step U642: the notebook of sightings looks

            var clouds = view.gameObject.AddComponent<CloudView>();
            clouds.View = view; clouds.Cam = cam;

            new GameObject("Sound").AddComponent<SoundView>().View = view;   // step U628: tones, wind, rain, the sea and music

            view.gameObject.AddComponent<PaceView>();                      // step U736: keeps the picture smooth on a slow phone

            var tool = view.gameObject.AddComponent<EarthTool>();
            tool.View = view; tool.Rig = rig; tool.Look = look;
        }
    }
}
