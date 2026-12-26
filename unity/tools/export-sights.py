#!/usr/bin/env python3
# The notebook of sightings (step U642): the prototype's SIGHT list for the game, written to Resources/TerraMir/sights.json.
#   python3 export-sights.py terraces-v540.html
# An entry: k its key, n its name, h the hint, g its group, f 1 when it is seen from afar; then how the game finds it: m the
# meshes that are drawn for it (by the names of export-world.js), kid the children's game or toy, man what a resident does,
# bld a building, none of them: Core/Notebook's own places. The page's groups are the seasons; this game keeps the summer, so
# they are places here, the hints speak of summer, and what only comes in another season or another look of the valley is left out.
import json, os, re, sys
from cove import cove

HERE = os.path.dirname(os.path.abspath(__file__)); page = open(sys.argv[1], encoding='utf8').read(); tools = open(os.path.join(HERE, 'export-world.js'), encoding='utf8').read()
OUT = os.path.join(HERE, '../TerraMir/Assets/TerraMir/Resources/TerraMir/sights.json')
GROUPS = ['Звери, птицы и погода долины', 'Жители и дети', 'Вечер и ночь', 'Острова и южные берега', 'Дальняя земля', 'Птичий остров', 'Тёплая земля', 'Коралловый риф и атолл']

NOT_HERE = set('''geese floe snowdrop srl318 lnk287 kls276 hock255 pozem251 valenok249 flake244 diamond238 iceyacht235 tits223 fir221 sap217
eggs197 roof195 firstsnow192 icecut143 leafsmoke135 glide134 umbrella127 ermine123
frost112 rake109 epiph107 breath105 roofsnow101 rug99 blizzard88 croc83 tumble80 turtle79 pile fair cobweb sleigh maslen snowman sled icefish
banya aurora carol icicle angel shovel parrot lizard eagle camel ibex monkey flamingo marmot climber morpho jerboa seal sloth dogsled glk304 lvw312 tsg314
sfort203 bullfinch'''.split())
FAR = set('eclipse243 comet178 balloon96 moon90 kitefest81 storm76 heatflash kite rainbow murmur firework star ship'.split())
MESH = {'reindeer': 'own_rdr_body', 'ptarmigan': 'own_pta_bird own_pta_fly', 'bfly': 'rs_bfl_wings', 'kupala': 'rs_kup_wreath', 'beekeeper': 'rs_bee_smoker', 'swarm75': 'rs_roj_cluster', 'bzr327': 'bzr_pies bzr_toys bzr_honey', 'mlk309': 'rs_mlk_saucer',
        'ptb305': 'ptb_black', 'crayfish201': 'rs_crf_bucket', 'milk122': 'rs_mk_pail', 'hat121': 'rs_ht_hat', 'shepherd119': 'rs_shp_horn', 'wash116': 'rs_ws_cloth', 'yoke114': 'rs_yk_yoke',
        'magpie120': 'magpie', 'otter118': 'otter', 'nightingale117': 'nightingale', 'lark113': 'lark', 'cuckoo110': 'cuckoo', 'rooster102': 'rooster', 'sail97': 'sb_hull', 'balloon96': 'bl_balloon',
        'lamp93': 'rs_lm_pole', 'rabbit': 'rabbit0 rabbit1 rabbit2 rabbit3', 'goat': 'goatbody', 'windmill': 'wm_sails', 'smith': 'hammer', 'kite': 'toy_kite',
        'herb193': 'rs_hrb_tuft rs_hrb_bun', 'window190': 'rs_wn_foam', 'nest156': 'rs_ls_nest', 'lantern': 'rs_lan_paper', 'bake138': 'kb_pit', 'nbox164': 'rs_sl_body', 'apple': 'rs_app_ladder', 'shear100': 'rs_sh_shears', 'split215': 'rs_kd_log', 'sweep94': 'rs_cs_brush', 'saw152': 'rs_pl_saw', 'wattle208': 'rs_wt_stake', 'dig154': 'rs_vk_spade', 'harvest173': 'rs_kp_fork', 'tarboat212': 'rs_smb_box', 'lime124': 'rs_lw_band', 'mole': 'rs_ml_mole', 'plough159': 'rs_pg_plough', 'sow160': 'rs_sv_basket', 'brush147': 'rs_hv_bundle'}
OWN = set('fishjump kitefest81'.split())   # places of their own though the page looks at a mesh
KID = {'ropeswing': 89, 'whb340': 1035, 'hut328': 1033, 'mel320': 1032, 'grl273': 1029, 'lap271': 1028, 'kosh268': 1027, 'udo266': 1026, 'cep263': 1025, 'sht260': 1024, 'tel259': 1023, 'gus256': 1022,
       'ruc252': 1021, 'kar250': 1020, 'rez248': 1019, 'more246': 1018, 'zay242': 1030, 'sack207': 1017, 'leap125': 1007, 'hopscotch': 1003, 'bubbles': 1002, 'rockhorse': 82, 'swingboat': 83,
       'ringtoss': 92, 'hide': 1015, 'stilts': 90, 'giantsteps': 87}
MAN = {'swim': 'Swim', 'painter': 'Paint', 'workbench': 'Wb', 'shadoof': 'Shd', 'gorodki': 'Gor', 'puppet': 'Pup', 'loom': 'Loom', 'archery': 'Arch', 'gazebo': 'Gz', 'basket': 'Bask', 'balalaika': 'Bal',
       'grind': 'Grind', 'story': 'Story', 'tea': 'Tea', 'rainbarrel': 'Pour', 'fishrack': 'Rack', 'spinner': 'Spin', 'checkers': 'Chk', 'house89': 'Hw', 'stargazer': 'Tele',
       'cabbage': 'Cab', 'ski': 'Ski'}   # step U910
HINT = {
 'reindeer': 'Стадо с оленёнком бродит по снежной долине на западе Большого острова: щиплет мох из-под снега и раскапывает его копытом',   # step U942: the lands of Glory's map
 'ptarmigan': 'Стайка ходит по снегу в снежной долине Большого острова и клюёт, а потом вся вспархивает и перелетает чуть дальше',
 # step U910: always summer here, the snow lies on the mountain only
 'cabbage': 'Житель рубит капусту сечкой в корыте и складывает её в кадку. Кадка есть в списке украшений',
 'ski': 'Жители катаются на лыжах по снежной горе, если поставить на снегу стойку с лыжами. Стойка есть в списке украшений',
 'broom224': 'Житель нарезает берёзовых веток, вяжет банные веники и вешает их сушиться в тени на жердь',
 'fluff229': 'В середине лета в воздухе летит тополиный пух, ложится на землю и сбивается ветром в белые валики у стен и камней',   # step U911
 'woodcock162': 'В начале лета, когда стемнеет, над деревьями медленно летит вальдшнеп и хоркает: «хорр-хорр, цвиссь»',
 # step U673: the waters of this island (IslandWaters), not the page's lakes
 'bto406': 'В заливе Дальней земли живут розовые речные дельфины: мама с детёнышем плавают рядом и то и дело выныривают подышать, выпуская облачко брызг',
 'jcn451': 'На мелководье северной бухты Тёплой земли среди листьев кувшинок живёт семья якан. На длинных-предлинных пальцах они ходят прямо по листьям, будто по воде. О птенцах заботится отец: стоит появиться опасности, птенцы бегут к нему, он опускает крылья шатром, и из-под них торчат только их тонкие ножки',
 'cpl463': 'У края северной бухты Тёплой земли охотится чёрная цапля. Она бродит по воде на длинных ногах, а потом вдруг раскидывает крылья зонтиком над головой. В тени под крыльями ей хорошо видно рыбок, и цапля ловко выхватывает одну клювом',
 'school': 'Днём дети идут в школу. Когда звенит звонок на перемену, они выбегают во двор', 'snail': 'После дождя к домам и тропинкам выползают улитки', 'stork': 'Живут на гнезде аиста. Гнездо есть в списке украшений', 'bee': 'Летают от ульев к цветам', 'bfly': 'Порхают над лугами',
 'paper': 'Дети пускают по прудам бумажные кораблики', 'crane': 'Пара журавлей живёт у озера на Большом острове. Иногда они танцуют: кланяются, подпрыгивают и раскрывают крылья',
 'swarm75': 'Пчёлы иногда вылетают из улья роем и повисают на дереве рядом', 'bog315': 'Тёмными ночами в конце лета над тихой водой у берега загораются бледные огоньки, плывут, мерцают и гаснут',
 'glh297': 'На поляне глухарь распускает хвост веером и поёт, к нему выходит соперник, они наскакивают друг на друга, и чужак убегает',
 'bsg290': 'В конце лета белка собирает грибы под деревом, по одному затаскивает их на ствол и оставляет сушиться', 'pyl288': 'В начале лета ветер стряхивает с хвойных деревьев жёлтые облака пыльцы, и она оседает на воде',
 'mushstr258': 'В конце лета житель у дома нанизывает грибы на нитку и вешает связку сушиться между двух жердей', 'chip253': 'В конце лета у опушки бурундук бегает от норки к пню и набивает щёки семечками',
 'jackdaw241': 'Галки сидят на краю дымящей трубы, перепрыгивают по кругу и кричат «чак-чак»', 'calf219': 'У коровы на ферме появляется пятнистый телёнок: ходит за мамой, взбрыкивает и скачет, а потом сосёт молоко, виляя хвостиком',
 'sandpiper214': 'В конце лета у самой воды бегает стайка куликов: догоняет волну, убегает от неё и разом взлетает', 'thresh213': 'В конце лета двое жителей молотят у фермы снопы цепами',
 'tadp206': 'В начале лета дети приседают у берега с банкой, зачерпывают воду с головастиками, разглядывают их и выпускают обратно', 'rut202': 'На лесной опушке два оленя трубят, ходят бок о бок и сшибаются рогами',
 'lapwing196': 'На лугу чибис бегает и клюёт, кувыркается в небе с криком «чьи вы?» и пикирует над подошедшими жителями',
 'bittern176': 'Вечерами в начале лета гудит в камышах у пруда, а если кто подойдёт, вытягивает клюв вверх и прикидывается камышинкой', 'brood153': 'У фермы наседка водит выводок жёлтых цыплят, а при тревоге прячет их под крылья',
 'maple150': 'В ветреный день с деревьев слетают крылатки и кружатся, как маленькие вертолётики', 'blackbird149': 'На лужайке дрозд прыгает, прислушивается и вытягивает из земли червяка',
 'whirl146': 'В ветреный день по земле проносится вихрь и крутит столбом листья и пыль', 'jay142': 'Сойка слетает с дерева с жёлудем в клюве, прячет его в ямку и прикрывает листком',
 'harebox133': 'На лугу два зайца встают на задние лапы, боксируют передними лапами и гоняются друг за другом по кругу',
 'grouse132': 'На поляне у леса чёрные тетерева распускают хвосты лирой, бормочут, подпрыгивают и наскакивают друг на друга, а серые тетёрки ходят рядом',
 'fieldfare126': 'Стайка дроздов-рябинников садится на рябины, плодовые деревья и деревья у домов клевать ягоды, а если подойдёт житель, с треском улетает', 'rook115': 'Грачи кричат на верхушках деревьев и носят веточки для гнёзд',
 'lark113': 'Поднимается над лугом высоко в небо, долго поёт, а потом камнем падает в траву', 'cuckoo110': 'Днём кукует на верхушке дерева, кланяясь и поднимая хвост',
 'dandelion103': 'Луг желтеет одуванчиками, потом они становятся белыми шариками, и ветер уносит пушинки', 'boar91': 'У лесной опушки роется кабаниха с полосатыми поросятами. Если рядом пройдёт житель, семейство с визгом убегает в лес',
 'swan85': 'На небольшом пруду живёт пара лебедей: плавают, ныряют за едой и складывают шеи сердечком. За ними плавают серые птенцы', 'squirrel': 'Бегает по деревьям у домов, иногда с орехом',
 'anthill163': 'У опушки высится муравейник из хвоинок: по тропкам к деревьям бегут муравьи', 'chafer158': 'В сумерках с гудением кружат у кроны дерева, присаживаются на листья и снова взлетают',
 'lynx151': 'В сумерках у лесной опушки бродит рысь с кисточками на ушах и прыгает в траву за мышью', 'nightingale117': 'В начале лета по вечерам поёт на кусте: трели, щелчки и посвисты',
 'wolf86': 'Летней ночью на дальний холм иногда выходит волк и протяжно воет, а издалека ему отвечает другой', 'bear84': 'У опушки леса бродит бурый медведь, иногда с медвежатами, и порой встаёт на задние лапы',
 'kite': 'В ветреные дни дети запускают змеев на лугу', 'hog': 'Вечерами ходит у кустов и у сада, иногда несёт яблоко на спине', 'murmur': 'Вечерами в конце лета над долиной кружит огромная стая скворцов',
 'hide': 'Дети играют в прятки: один считает, остальные прячутся за деревьями и домами', 'moose': 'Лось с широкими рогами, лосиха и лосёнок бродят по Лесному острову',
 'olp280': 'На камнях горного ручья Дальней земли тёмная птичка с белой грудкой приседает, ныряет под струю и выходит с личинкой в клюве',
 'bake138': 'Вечерами в конце лета дети разводят на лужайке костёр, пекут в золе картошку, перекидывают горячую из руки в руку и едят',
 'plough159': 'В начале лета житель с лошадью пашет полосу земли, а за плугом по свежей борозде скачут грачи',
 'sow160': 'После пахоты житель с лукошком разбрасывает зерно по бороздам, а потом полоса зеленеет всходами',
 'brush147': 'Житель собирает у опушки сухие ветки, вяжет их в вязанку и несёт домой на спине',
 'lime124': 'В первой половине лета житель с ведром извести белит стволы деревьев, и белые полосы остаются на них',
 'mole': 'В первой половине лета на лугах вырастают кротовины, а из них иногда выглядывает крот',
 'tarboat212': 'Житель разводит на берегу костёр, греет котелок смолы и смолит перевёрнутую лодку',
 'harvest173': 'В конце лета житель копает у дома картошку вилами, собирает её в корзину и уносит в дом',
 'dig154': 'В начале лета житель вскапывает у дома грядку в девять квадратов: потом на ней проклёвываются ростки',
 'wattle208': 'Житель у дома вбивает колья и оплетает их прутьями: готовый плетень стоит несколько минут',
 'saw152': 'Двое жителей у дома пилят бревно двуручной пилой: каждый тянет на себя, сыплются опилки, чурбаки падают в кучу',
 'sweep94': 'Трубочист в чёрном и в цилиндре приставляет лестницу к дому, забирается на крышу и чистит трубу щёткой на верёвке. Встретить его — к удаче',
 'split215': 'Житель у дома раскалывает чурки колуном на колоде: половинки разлетаются в стороны, а потом ложатся в поленницу',
 'shear100': 'В начале лета житель стрижёт овцу ножницами: шерсть летит клочьями и ложится белой кучкой, а остриженная овца уходит пастись налегке',
 'apple': 'В конце лета яблоки краснеют, и жители собирают их с лестницы. Яблоня есть в списке украшений',
 'nbox164': 'Житель прибивает к дереву скворечник, а вскоре в нём селятся скворцы: поют на жёрдочке и ныряют в леток',
 'window190': 'Житель с ведром моет окно дома: намыливает тряпкой, протирает до блеска, и стекло сверкает', 'lantern': 'Летним вечером жители пускают их в небо от костра',
 'firework': 'На празднике вечером взлетает над ратушей', 'comet178': 'Изредка в конце лета две ночи над долиной видна комета с длинным хвостом', 'mist': 'Тихими вечерами над прудами стелется туман',
}
def summer(t):   # the seasons the page tells of
    for a, b in ((r'(Весной и летом|Летом и осенью|С (конца )?весны до (начала )?осени|Весной, летом и в начале осени|В тёплое время года|В тёплую пору|Летними, весенними и осенними)( днём)?,? ', lambda m: 'Днём ' if m[4] else ''),
                 (r'^С конца весны ', ''), (r'После тёплого летнего или осеннего дождя', 'После тёплого дождя'), (r', весной с медвежатами,', ', иногда с медвежатами,'), (r', к зиме белеют', ''), (r'в траву или в снег', 'в траву'), (r', осенью он [^.,]*', '')):
        t = re.sub(a, b, t)
    return re.sub(r'(^|\. )([а-яё])', lambda m: m[1] + m[2].upper(), t)
one = {}
for m in re.finditer(r'one\("([A-Za-z0-9_]+)",\s*(?:merge\(\[\{geo:)?([A-Za-z_][\w.\[\]]*?)\.geometry', tools): one.setdefault(m[2], m[1])
rows = page.split('\n'); a = next(i for i, l in enumerate(rows) if l.startswith('const SIGHT=[')); b = next(i for i in range(a + 1, len(rows)) if rows[i].rstrip().endswith(']];')); out = []; seen = set()
for l in rows[a + 1:b + 1]:
    m = re.match(r"\s*\['([^']+)','([^']+)','((?:[^'\\]|\\.)*)','((?:[^'\\]|\\.)*)',(.*)$", l)
    if not m: sys.exit('cannot read: ' + l[:90])
    k, season, name, hint, how = m.groups()
    if k in NOT_HERE: continue
    hint = summer(HINT.get(k, hint).replace("\\'", "'")); e = {'k': k, 'n': name, 'h': hint}
    if k in OWN: e['at'] = 1
    elif k in MESH: e['m'] = MESH[k].split()
    elif k in KID: e['kid'] = KID[k]
    elif k in MAN: e['man'] = MAN[k]
    else:
        ms = [one[x] for x in dict.fromkeys(re.findall(r'\b[A-Za-z_]\w*(?:\[\d+\]\.\w+)?', how)) if x in one]
        if ms: e['m'] = ms
        else: e['at'] = 1
    if k in FAR: e['f'] = 1
    t = name + ' ' + hint
    e['g'] = 7 if re.search('атолл', t) else 6 if re.search(r'Тёпл\w+ земл|Дымной гор', t, re.I) else 5 if re.search(r'Птичь\w+ остров', t) else 4 if re.search(r'Дальн\w+ земл', t) else 3 if re.search(r'Больш\w+ остров|Южн\w+ земл|Лесн\w+ остров|Горн\w+ остров|южн\w+ (земел|земл|берег)', t, re.I) \
        else 1 if 'kid' in e or 'man' in e or re.search(r'\b(жител|дет(и|ей|ям)\b|дево|мальч|сосед|кузнец|рыбак|старик|бабушк|пастух|косар|хозя|молод)', t, re.I) else 2 if season == 'Вечер' or re.search('вечер|ноч', hint) else 0
    e['h'] = cove(e['h'])   # the reef's place on this island; its entries stay in the atoll's group
    if k in seen: sys.exit('twice: ' + k)
    seen.add(k); out.append(e)
    if k == 'sow160': out.append({'k': 'reap900', 'n': 'Жатва', 'h': 'Когда рожь на вспаханной полосе пожелтеет, один житель косит её, а другой вяжет снопы', 'm': ['rs_rp_stook'], 'g': 1})   # step U900: this game's own
for k in list(MESH) + list(KID) + list(MAN) + list(HINT):
    if k not in seen: print('no such entry:', k)
json.dump({'groups': GROUPS, 'list': out}, open(OUT, 'w', encoding='utf8'), ensure_ascii=False, separators=(',', ':')); print(len(out), 'entries,', os.path.getsize(OUT), 'bytes')
for g, n in enumerate(GROUPS): print(n, sum(e['g'] == g for e in out))
print('own places:', ' '.join(e['k'] for e in out if 'at' in e))
if '-v' in sys.argv:
    for e in out: print(e['g'], e['k'], e['n'], e.get('m') or e.get('kid') or e.get('man') or '-', '|', e['h'][:100])
