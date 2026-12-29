# Стенд: вся игра без Unity

`Fake.cs` заменяет ту часть UnityEngine, которой пользуется папка Runtime, и ничего не рисует, а только считает. `Play.cs` запускает игру целиком: сцена строится как на телефоне (Bootstrap), дальше идут кадры.

- `./run.sh seconds=60` — новая игра, минута.
- `./run.sh mid round=5 seconds=3600 dt=.1 clock=0` — час в посёлке середины игры (22 жителя, 20 построек), камера ходит вокруг дома управления.
- `./run.sh late tour poke seconds=3600 dt=.1 clock=0` — час по всей карте с открытыми землями; `poke` спрашивает все места блокнота наблюдений.

В конце печатаются: время кадра и самые дорогие части, мусор за кадр, число отрисовок, сцены, которые ни разу не начались (и как часто у них выполняется Ok), ошибки. Любое исключение печатается со стеком, как только случится.

Времена сняты на сервере; на телефоне они в несколько раз больше (не измерено). Шейдеры, звук и вид стенд не проверяет.

## Снимок кадра

`shot/shoot.sh кадр.png "mid seconds=20 dt=.1 tap=Стройка;Город" scale=.5` играет, нажимает названные кнопки (или место сцены: `@x,y` в точках экрана; место интерфейса: `!x,y`) и рисует последний кадр в Chromium. Шейдеры настоящие: `shaders.py` переводит файлы из Resources/TerraMir/Shaders в GLSL (это и проверка, что они собираются), `Shot.cs` записывает всё, что кадр просил нарисовать, `draw.js` рисует: тени, глубину для моря, цвет, затем кнопки и надписи.

- `size=1280x720`: другой экран; `nogui`: без кнопок; `near=x,y;x,y`: что нарисовано в этих точках.
- В конце печатается, какой текст не помещается на своём месте.

Шрифт и сглаживание не те, что на телефоне; постобработка (`IslandLook`) повторена приблизительно.

`robot=6` (days; `robot=6,10,4`: 10 minutes, 4 times a day) is a player who starts a new game and does what the card «Следующий шаг» and the
campaign's goals ask for, the game closed in between: it writes down when each thing was built or opened, what was waited for and where it could go
no further. `skip=1` spends spare coins on the building clocks, `ads=1` takes the daily ads, `timber=0` never buys goods for coins (step U859: whatever is short is bought). Six days take a minute.
With `on=1` it plays on after the feast, by the card and the journal's goals, until the finale (step U853).
`on=2` goes on with the 37 deeds and with what the residents ask for (RobotDeeds.cs, step U858); at the end of each time it says which are left and what they wait for. `KEEP=FOLDER ./robot.sh …` keeps a copy of the save after
`eager=1` (RobotEager.cs, step U895): while the campaign's step only takes its time it does everything the line «Пока ждёте» and the journal offer; `CANNOT work at` = an offer that led nowhere.
`careless=SEED[,TIMES[,EACH]]` (RobotCareless.cs, step U885): in the first TIMES times (one) it also does something thoughtless every EACH seconds (2): builds, digs, fells and pulls down anywhere. What it cannot get out of any more shows as «no place for», «NO WAY» or a deed that stays `left`.
each time, `FROM=N KEEP=FOLDER` goes on after the N-th: the deeds alone can be tried again without the first hour.
In one run the game stays in memory between the times; `./robot.sh 6 skip=1` closes it for real and opens it again from its save each time (that is
`robot=6 session=n save=1` for one time after another).

`monkey.sh SEED [TIMES] [presses=N] [cuts=1] [size=WxH] [large=1]` (step U899) is a player who presses everything (Monkey.cs): buttons, the land, lists, two fingers, «Back», the phone put away for hours. After every press
the stores, the places of the buildings, the residents and the camera are looked over; `STUCK` = «Back» does not lead to the bare valley. `FROM=FOLDER` begins with a save; `monkey=SEED presses=N shot=FOLDER` photographs where the
presses led, the same ones every time.

`field=SECONDS[,X,Z[,DIST]]` (step U900, Acre.cs) shows the ploughed field near a place so long after it was sown (shoots at 60, green rye at 140, ripe at 300, then the reapers come); under 0: ploughing begins there now. Each change is said.
With `shot=` the picture is of the moment the robot stops playing: what a player sees after so many minutes. A tap `=x0,y0,x1,y1` puts a finger on the
scene, draws it along and leaves it there: a bridge or a stair being laid.

The tap `#topped` finishes the three buildings nearest to the middle of the picture once more: a jump, dust and stars (Core/Ovation, step U1088); with `soon=.8` the picture is taken so long afterwards.

More options: `throw=1` lets earth, torn grass, drops and chips fly up where the camera looks (Core/Scatter, step U1081); `board=1` (with a picture) lays the small pictures of all buildings side by side, `board=decor` those of the decorations, `board=finds` the journal's finds (steps U834, U837); `path=I0,J0,I1,J1[,KIND];…` lays paths in straight strokes (kinds: Core/Lanes, step U857), prints how many cells each laid; `paint=1` paints every house and workshop by chance, `paint=WALL,ROOF` all alike, a tap `#paint:WALL,ROOF` the one whose card is open (step U856); `dress=1` puts everyone in other clothes, `zoo=hats` stands all that is worn on the head side by side, the tap `#wear:HAIR,GARB,CLOTH` dresses whom «Имя и наряд» shows (step U854); `soon=.05` takes the picture so long after the press of `tap=`, while a sheet still comes in (step U830); `tidings=1` lists the messages of the run and what a touch on each would show (`tap=#told` touches the one on the screen, `tap=#done:sawmill` finishes a building or restores a ruin); `film=FILE` is what a photograph of the valley shows (step U842: raw, four bytes a point, the lowest row first, 1692 × 972 for the postcard); `old=STAGE[,K[,DIST]]` puts the seven old places of the archipelago (step U841) at that stage, 0 unseen to 4 restored, with the camera at the K-th, `tap=#old:K` goes to one and opens its card; `busy=x0,z0,x1,z1` lists the level places of 3×3 cells in that part of the map and which scenes use them; `stage=2` puts the campaign at that stage, with 200 coins; `sheet=trade` or `sheet=ship` opens the market's or the merchant's sheet (with `shot=`), `sheet=finale` the last goal's, with its postcard (`film=` is what is on it); `kids=1` counts the children's games; `zones=1` lists the pieces of land the residents can walk about in and who is on them; `alloc=1` says which types the memory of a frame goes to; `guimem=1` and what for, in the order in which the interface is drawn; a view's line ends with «over 16 KB in N of M» when its garbage comes in lumps, and what the stand itself copies is left out (step U832); `inits=1` lists the animals of LandView that found no place (step U831); `ever=1` the entries of the notebook that were neither seen nor drawn in the whole run (with a tour from nearer than 20: `late tour stay=11 step=9 cam=14,16,16 seconds=5000 prof=0`, or `late decor=70 round=10 stay=20` for the village); `where=farm,mill` where these buildings stand.
tells how much garbage each menu button and label leaves in a frame; `save=1` starts from the save the last run left in UNITY_SAVE. `late` lays bridges
to the other islands as a player would. The report's «5th worst» leaves out most of what only happens once (the first run of a method is slow here, not
in the built game).

`when=Class.Field,VALUE[,SECONDS]` with `mesh=` waits until a number of that scene has come to the value (`when=CamelTrain.Kneel,1,2 mesh=own_cml_rug,3`: the camels lie).
`stare=DISTANCE[,UP[,TURN]]` with `mesh=` or `see=` (step U1009): the picture is taken from this near, UP over the thing, TURN radians round it; the game's own camera comes no nearer than 9 units (`mesh=own_lime_meadow4,9 stare=1.1,.4`). With `catch=` it looks at the scene (`catch=Laundry:dry stare=1.1,.4`, step U1094).
`catch=Class:state,dist` starts that scene (a class of LandView's Scenes) as soon as it can be, and ends the run with the camera on it once it is in that
state: `shot/shoot.sh wash.png "late cam=16,16,12 seconds=170 dt=.1 catch=WindowWasher:soap,9" nogui` is a picture of the scene at work.
The state may be left out (any but the walk there), `tour` or `round` looks for a place, `natural=1` waits until the scene starts by itself, `folk=3` lists
the residents within 3 cells of it. `seen=1` counts how many scenes began where the camera does not see them (`seen=page`: with the page's rules only),
`sight=i0,j0,i1,j1` maps the cells hidden from the camera, `turf=…` the cells drawn as grass, `bounds=1` lists the sizes of the trees, rocks and plants.

`now=40` presses «Показать» of the notebook's «Прямо сейчас» forty times (eight seconds between) and tells how often the thing was noted after the flight.

`ways=1` tells how the residents and the children walk: the share of their steps through a tree, a rock or a plant, and how often they turn
(`ways=page`: cell by cell, as on the page).

`swipe=x0,y0,x1,y1[,seconds]` draws a finger over the picture and tells where the camera goes after it is lifted; among the taps `~x0,y0,x1,y1` draws a list along. What a tap copies (menu, «Для отзыва») is printed as «copied:». `v600` moves the open list down by so many points. `until:WORDS` lets the game go on until the interface says them (a minute at most), `#build:lumber` puts up a building of a kind at once. `#3` touches the fourth resident and `#c0` the first child, `#wish` and `#ship` bring the camera to a resident's wish and to the trade ship (and call them, when there are none). `phone=1` turns the reminders on as on a phone; then the tap `#away` sends the game to the background and prints what the phone would tell.
`who=Sit` (or `Up`, `Lie`, `Ground` …: Core/Figure's stances and hands; `who=Sit:3` the third such place; `who=kid27` a child at that game) ends the run with the camera close to such a resident; `who=Talk` and `who=Wave` (talking residents, the tapped one waving), `who=dec20` (a decoration by its kind).
The tap `#book:GROUP[,Y]` opens the notebook at a section, scrolled Y pixels down (step U911). `sit=T,SECONDS[,HOWMANY]` sends residents with nothing to do to the first decoration of type T at once and ends the run SECONDS later with the camera on it (step U910; with `put=T:x,z;x,z|T:x,z`, decorations on these cells).
`row=1` puts residents in three rows before the camera; `hold=N` with `catch=Class:state` waits N seconds more in that state. `crowd=1` counts the residents drawn in each other (`crowd=page`: without Core/Elbows).

`photos=ПАПКА [most=12] [after=СЕКУНД]`: каждый снимок, который делает блокнот наблюдений (AlbumView), записывается в свою папку; рисует его `node shot/shot.js ПАПКА/ключ шейдеры.json кадр.png nogui`. Сам стенд снимков не рисует: в сохранении лежат пустышки. `until=СЛОВА`: игра идёт, пока эти слова не появятся на экране.

`weather=fog` (or `rain`, `clear`): such weather all the time. A tap also finds a button by its GUIContent tooltip (the buttons that show a picture instead of a word). `stock=20`: so much of everything in the store (a made-up town has it full, so nobody works). `pace=1`: the game takes `dt` for the pace of a slow phone and makes itself cheaper. `arrive=1`: the camera begins high above and comes down (the first 3.4 s; with `warm=0`).

`pier=N` puts the pier in another place (the Nth of those that differ in height and direction; `pier=N,office`, `pier=N,build`, `pier=none`; step U784, look with `who=bldpier`), `sparing=0` draws everything, seen or not (step U769, `Draws.Sparing`), `hid=1` lists what is drawn inside the crowns of the trees, where nobody sees it (step U770, Hid.cs; what clings to a trunk is counted too), `what=x,y,r` (with `shot=`) lists the meshes drawn within r pixels of a place of the picture, `trunks=0` draws the animals without the trunks of step U763 (`Torsos.Works`), `feet=1` lists the meshes that stand on the ground beside the place where it is drawn (step U760: `LandShape.Underfoot`), `places=1` where each wild scene has found its place, to compare two builds.

`news=K` begins as after an update from version K: «Что нового» opens by itself (step U844; without it the news counts as read). `phone=1` also prints what the phone's small motor would have done (`pushes:`).

`moves=N` takes some building or site to another place near it every N seconds of the game, and now and then begins a site or calls one off (steps U847, U850), to find scenes that do not get over it: `late tour stay=8 moves=5 dt=.1 seconds=1500 prof=0`.

`large=0` or `large=1`: the interface without or with «Крупный вид» (step U848); without the option the size of the screen decides, and the stand's usual screen is a phone with small letters, so it is large.

Fingers on the scene among the taps (step U849): `&x0,y0,x1,y1` draws one over it in half a second (an outline under it goes along, otherwise the map), `&DEG` turns two in the middle against the clock and prints how far the ground slipped under them. `#clock:SECONDS` puts the phone's clock on or back (step U860). `#bow` puts the rainbow over the place the camera looks at (step U902). `eve=0…1` keeps the light of such an hour (the sun's place stays the clock's: the sun goes down at about 190 s of the 300 s day); on a walk `#turn:DEG,DEG` turns the view round and up, and `#sky:DEG` lifts the camera and looks at the sky so many degrees beside the sun or the moon (step U903).

`huddle=2` (step U890) also tells who stands in one of another kind, residents with them (`HUDDLE=ONE/OTHER` prints such a pair's places, `HUDDLE=@x,z` who is near a place); `huddle=1` tells which kinds of animals stand or go in one another: in how much of their time in the picture, how near at worst, where and when (`HUDDLE=MESH` in the environment also prints the places of one kind); `from=SECONDS` lets `mesh=NAME,dist` look for its mesh only after so long (step U889).
`crowds=1` tells how many idle residents share a cell or stand on a decoration at the end, and what the largest groups do; `mesh=all` lists every mesh of the last frame (step U861). `crowds=SECONDS` tells who stood in a tree, a bush or a boulder meanwhile, and for how much of the time (step U973). The environment variable `HEAVY=CLASS` prints the frames in which a component makes more than 16 KB of garbage (step U974).

`starts=1` prints how long the game takes to begin: each behaviour's Awake and Start and the first five frames, then ends. The first run of a function is slow in the stand (it is compiled then); nearer to a phone is
`dotnet publish -c Release -r linux-x64 --self-contained false -p:PublishReadyToRun=true -o DIR game.csproj`. `meshes=FILE` writes the name, size and sum of every mesh made at the start, the buildings and
decorations nobody has asked for yet as well: two versions of a change that must not alter a model give the same file, but for the coarse copies that a picture run makes as it goes (step U863).
From step U1082 on `starts=1` leaves out the time of compiling, tells the first frame by behaviour and what each part of HenView took in it. Compare `meshes=FILE` with `slim=0`: when a model gives its numbers over to the chip depends
on how fast the computer is. The buildings are shaped by other threads (Runtime/Hands, Making, Sheet); a thread that asks the engine for a mesh, the time or a resource is refused here as in Unity ("can only be called from the main thread").

`rehearse=1`: the steps with which the real game tries itself out (unity/tools/rehearsal), every sheet and building, without Unity. `rehearse=NAME` stops after the step of that name, for its picture (step U912). `strolls=SECONDS many=N each=DT`: beside N residents, in frames of DT; it says too how often the camera looks from high above and whether whoever is walked with is drawn, and how often the lens is in the ground, beside whom and how deep (step U1097). `sunk=SECONDS`: residents whose feet stay in the ground or over it, by scene.
`statues=1` (`statues=2`: the twelve presents of the neighbours, Core/Souvenirs, step U896; in rows `zoo=decor:dec_105,…,dec_116@0`): the ten statues of the notebook (Core/Statues, step U865) stand round the place the camera looks at. Their models in rows: `zoo=decor:dec_95,dec_96,…,dec_104@0`. `cam=X,Z,DIST,PITCH,YAW`: the last two (radians; .72 and .19 unless told) let the camera look flatter or from another side (step U906). `zoo=site:bld_house_v0,hall@160` shows buildings as they stand, turned so many degrees (step U880; with `cam=2,50,11` they stand over the open sea).

`dyes=K`: one of each decoration that can be painted (Core/Dyes, step U867) round that place, the first in the colour K, the next in the one after it; 0: all as they came.
`heap=N` says at the end what the game keeps in memory: the N largest fields that lead to it, and the meshes by name (`*`: given over to the graphics chip, no copy for the scripts). A mesh given over so
answers a reading or a writing with Unity's error here too. `cuts=1` prints which texts Unity would cut off, with the names of the methods that draw them: best with `rehearse=1 size=1280x576 large=0`, for the padding of a label (3 pixels above and below, whatever the size) is felt most on a small screen (step U888). The tap `#wall:KIND` puts a wall round the first building of that kind that is cut off by it, and opens its card (step U887). The tap `#kid` begins a walk beside a child, `#kid:home` beside one who goes home a second later (step U1017). The tap `#short` is a phone that runs short of memory (step U864). `beasts=SECONDS [many=N]` goes on a walk beside the nearest N animals, one after another (step U877): how large each is in the picture, how often it is hidden; with `shot=` the picture is beside the last of them; `only=KEY,KEY` (keys of the notebook, step U878) waits up to two minutes for just these. The last line of a run says for how many seconds the game drew only thirty pictures a second, since nobody touched it and the view stood (step U879). The tap `#go:KEY` goes to the nearest of an entry of the notebook. `used=1` counts the models that were made and those that were drawn at all, and names the largest that were made for nothing (step U876: an animal is shaped when it is first seen, Runtime/Forge). `strolls=SECONDS` walks so long beside each of twenty residents (step U875, Core/Stroll) and says how far off and how high the camera was, how fast it turned, how often it came too near or stood among something, how often a third of the picture was something right before the lens, and how often whoever is walked with could not be seen (step U909); the tap `#strolls:SECONDS,K,T` goes the same walks up to the time T of the K-th, for a picture. `soon=SECONDS` takes the picture so long after the last tap (a button's, or since step U874 a touch on the land too) instead of half a second: the way to see a movement; the tap `#view` says where the camera is.
