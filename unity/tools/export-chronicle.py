#!/usr/bin/env python3
# The chronicle's texts (step U643): the prototype's chronOnce(key, text) for the events this game has, and its buildings
# (CHRON_B), written to Resources/TerraMir/chronicle.json as {"k": [keys], "t": [texts]}.
#   python3 export-chronicle.py terraces-v540.html
# A key is taken when the game's own code has it as a string. This game keeps the summer, so the texts name no other season.
import glob, json, os, re, sys
from cove import cove

HERE = os.path.dirname(os.path.abspath(__file__)); GAME = os.path.join(HERE, '../TerraMir/Assets/TerraMir'); page = open(sys.argv[1], encoding='utf8').read()
code = ''.join(open(p, encoding='utf8').read() for p in glob.glob(GAME + '/Core/*.cs') + glob.glob(GAME + '/Runtime/*.cs')); here = set(re.findall(r'"([^"\n]+)"', code))
TEXT = {   # a key the page uses for two events, a text that depends on the season, a text of another season
 'cab1': 'Жители впервые нарубили капусты и сложили её в кадку', 'ski1': 'Жители впервые катались на лыжах по снежному склону', 'chafer1': 'В сумерках впервые загудели майские жуки',   # step U910
 'moon1': 'Над морем взошла полная луна, и на воде легла лунная дорожка',
 'woodcock1': 'В сумерках над лесом впервые потянул вальдшнеп', 'bittern1': 'Вечером в камышах впервые загудела выпь',
 'bto406': 'В заливе Дальней земли живут розовые речные дельфины: мама с детёнышем то и дело выныривают подышать', 'cpl463': 'В бухте Тёплой земли чёрная цапля раскрыла крылья зонтиком над водой и поймала рыбку',   # step U673
 'plough1': 'Впервые вспахали полосу земли на лошади', 'brush1': 'Житель впервые принёс домой вязанку хвороста с опушки', 'sow1': 'На вспаханной полосе впервые посеяли зерно', 'lime1': 'Жители впервые побелили стволы деревьев', 'mole1': 'На лугах появились кротовины и выглянул крот', 'harvest1': 'В конце лета житель впервые выкопал у дома молодую картошку', 'dig1': 'Житель впервые вскопал у дома грядку', 'saw152': 'Жители впервые пилили дрова двуручной пилой', 'shear1': 'Жители впервые остригли овцу, шерсть пойдёт на пряжу', 'apple1': 'В конце лета жители впервые собирали яблоки', 'starling1': 'В скворечнике поселились скворцы', 'window1': 'Житель впервые вымыл окно дома', 'potato1': 'Вечером дети впервые пекли картошку в костре',
 'geese1': 'Гуси с фермы гуськом сходили к воде поплавать', 'tel259': 'Дети впервые играли в «Испорченный телефон»', 'bed1': 'Житель впервые полил клумбу из лейки', 'hog1': 'У кустов показался ёжик',
 'cuckoo1': 'На верхушке дерева впервые закуковала кукушка', 'rook1': 'Прилетели грачи и начали вить гнёзда', 'ff1': 'Прилетели дрозды-рябинники клевать ягоды', 'tt1': 'На поляне у леса впервые токовали тетерева',
 'hbox1': 'На лугу впервые боксировали зайцы', 'jay1': 'Сойка впервые прятала жёлуди про запас', 'maple1': 'Ветер впервые закружил над деревьями крылатки', 'rut1': 'На лесной опушке впервые бились олени',
 'calf1': 'У коровы на ферме появился телёнок', 'jackdaw1': 'Галки впервые грелись на печной трубе', 'mur1': 'Вечером в конце лета над долиной закружила огромная стая скворцов',
 'wolf2': 'Летней ночью на дальнем холме выл волк, и ему отвечал другой', 'bay-visit': 'Первая лодка пересекла Синий пролив', 'bay-home': 'Рыбаки вошли в родную гавань'}
out = {}
for m in re.finditer(r"chronOnce\('([^']+)','((?:[^'\\]|\\.)*)'\)", page):
    if m[1] in here: out.setdefault(m[1], TEXT.get(m[1], m[2].replace("\\'", "'")).rstrip('.'))
for k, t in TEXT.items(): out.setdefault(k, t)
out['reap1'] = 'На вспаханной полосе впервые сжали рожь и поставили снопы'   # step U900: this game's own (Core/Reaping)
m = re.search(r'const LANDS=\[null.*?\n\s*(\{name:.*?)\];', page, re.S)
for k, n in enumerate(re.findall(r"\{name:'([^']+)'", m[1])): out['land%d' % (k + 1)] = 'Корабль с верфи открыл новую землю: ' + n
m = re.search(r'const CHRON_B=\{(.*?)\};', page, re.S)
for k, t in re.findall(r"(\w+):'((?:[^'\\]|\\.)*)'", m[1]): out['b:' + k] = t
out = {k: cove(t) for k, t in out.items()}   # step U672: the reef's place on this island
for k, t in out.items():
    if re.search('осен|весн|зим', t, re.I) and not re.search('зимород', t): print('a season:', k, t)
json.dump({'k': list(out), 't': list(out.values())}, open(GAME + '/Resources/TerraMir/chronicle.json', 'w', encoding='utf8'), ensure_ascii=False, separators=(',', ':'))
print(len(out), 'texts;', [out['land%d' % k] for k in (1, 8)], sum(k.startswith('b:') for k in out), 'buildings')
