using System;

namespace TerraMir.Core
{
    public sealed class FestivalVenue
    {
        public readonly string Key, Name, Goods;
        public readonly int Stage, Minutes, Coins, Wood, Stone;
        public FestivalVenue(string key, string name, int stage, int minutes, int coins, string goods, int wood, int stone)
        { Key=key; Name=name; Stage=stage; Minutes=minutes; Coins=coins; Goods=goods; Wood=wood; Stone=stone; }
        public string GoodsName => Goods=="food" ? "еда" : Goods=="cloth" ? "ткань" : "";
        public string Offer => Coins+" "+IslandCampaign.CoinWord(Coins)+(Goods=="" ? "" : " + 1 "+GoodsName)+" за "+Minutes+" мин";
    }

    public sealed class IslandWonder
    {
        public readonly string Key, Name, Story;
        public readonly int X, Z, Region, Fee, Prize, Marks;
        public IslandWonder(string key,string name,string story,int x,int z,int region,int fee,int prize,int marks)
        { Key=key; Name=name; Story=story; X=x; Z=z; Region=region; Fee=fee; Prize=prize; Marks=marks; }
    }

    public sealed class IslandCampaign
    {
        public static readonly string[] Chapters={"Высадка","Первые соседи","Поселковая площадь","Морская община","Союз островов"};
        public static readonly FestivalVenue[] Venues={
            new FestivalVenue("songcourt","Двор сказителей",1,2,4,"",3,0),
            new FestivalVenue("ringyard","Площадка для колец",1,3,6,"",4,0),
            new FestivalVenue("feastgrove","Праздничная роща",2,4,7,"food",5,2),
            new FestivalVenue("dyefair","Ярмарка ткачей",3,5,9,"cloth",6,2)
        };
        public static readonly IslandWonder[] Wonders={
            new IslandWonder("solstice","Круг солнцестояния","На рассвете луч проходит между двумя каменными воротами. Жители вернули кругу его календарь.",20,38,1,6,16,1),
            new IslandWonder("tide","Святилище прилива","Зарубки на ступенях показывают высоту воды. По ним мореходы выбирали час отплытия.",58,30,3,10,26,2),
            new IslandWonder("stars","Звёздная обсерватория","Три визира отмечают ход зимних звёзд. У поселения появился собственный звёздный календарь.",60,9,2,8,21,2)
        };
        readonly Construction town;
        public int Stage, Discoveries;
        public bool FestivalHeld;
        public Neighbours Letters;     // the letters of the neighbouring islands (step U896), null as well
        public Mysteries Places;       // the old places of the archipelago (step U841), null: there are none in this world
        public bool Active => town.Land.ArtRevision >= 455;
        public int Slots => 2*Stage;
        public int Used {get{int n=0;foreach(var b in town.List)if(Venue(b.T)!=null)n++;return n;}}
        public IslandCampaign(Construction sites) {town=sites;}
        // step U675: asked for every building in every frame, so without a search that leaves garbage behind
        public static FestivalVenue Venue(string key)
        {
            if(key!=null) foreach(var v in Venues) if(v.Key==key) return v;
            return null;
        }
        public string NextGoal
        {
            get {
                switch(Stage) {
                    case 0:return "Постройте первый жилой дом";
                    case 1:return "3 дома, лесорубы, собиратель и 5 минут в поселении";
                    case 2:return "5 домов, причал, готовое место досуга и 15 минут в поселении";
                    case 3:return "7 домов, 2 готовых места досуга, новая земля и 30 минут в поселении";
                    default:return FestivalHeld ? "Праздник состоялся. Острова открыты для свободной игры." : "Откройте восемь земель, изучите три памятника и устройте Праздник архипелага";
                }
            }
        }
        public Action<int> Reached;   // step U713: a stage has begun; Milestones.FEAST: the feast has been held
        public void Advance()
        {
            if(!Active || Stage>=4) return;
            int homes=town.HouseN(), venues=town.List.FindAll(b=>b.Done && !b.Ruin && Venue(b.T)!=null).Count;
            double seconds=town.Folk?.Journal?.PlayT??0;
            while(Stage<4) {
                bool reached=Stage==0 ? homes>=1 : Stage==1 ? homes>=3 && town.WorksAs("lumber") && town.WorksAs("gather") && seconds>=300 :
                    Stage==2 ? homes>=5 && town.WorksAs("pier") && venues>=1 && seconds>=900 :
                    homes>=7 && venues>=2 && Array.IndexOf(town.Lands.Open,true,1)>=1 && seconds>=1800;
                if(!reached) break;
                Stage++;town.Stock.Coins+=Stage*4;town.Stock.Amber+=AmberShop.StageAmber;town.Version++;   // step U509: a stage also gives amber
                town.NotifyChapter(Chapters[Stage]+" · монеты +"+Stage*4+", янтарь +"+AmberShop.StageAmber+". Открыто: "+Unlocks(Stage)); Reached?.Invoke(Stage);
            }
        }
        // step U457: what the next stage still lacks, in Advance's own terms; "" when nothing (or no next stage)
        public string Missing()
        {
            if(!Active || Stage>=4) return "";
            int homes=town.HouseN(), venues=town.List.FindAll(b=>b.Done && !b.Ruin && Venue(b.T)!=null).Count;
            double seconds=town.Folk?.Journal?.PlayT??0;
            int needH=Stage==0?1:Stage==1?3:Stage==2?5:7, needV=Stage==2?1:Stage==3?2:0, needS=Stage==1?300:Stage==2?900:Stage==3?1800:0;
            var parts=new System.Collections.Generic.List<string>();
            if(homes<needH) parts.Add(Homes(needH-homes));
            if(Stage==1 && !town.WorksAs("lumber")) parts.Add("готовый дом лесорубов");
            if(Stage==1 && !town.WorksAs("gather")) parts.Add("готовая хижина собирателя");
            if(Stage==2 && !town.WorksAs("pier")) parts.Add("готовый причал");
            if(venues<needV) parts.Add(needV-venues==1 ? "одно готовое место досуга" : "два готовых места досуга");
            if(Stage==3 && Array.IndexOf(town.Lands.Open,true,1)<1) parts.Add("открытая новая земля");
            if(seconds<needS) parts.Add((int)Math.Ceiling((needS-seconds)/60)+" мин в поселении");
            return parts.Count==0 ? "" : "Ещё нужно: "+string.Join(", ",parts);
        }
        static string Homes(int n) => n==1 ? "1 дом" : n<5 ? n+" дома" : n+" домов";
        // step U462: what a new stage opens, said when it is reached (from the stage table of START-HERE-U455)
        public static string Unlocks(int stage)
        {
            switch(stage) {
                case 1:return "двор сказителей, площадка для колец, низкие террасы";
                case 2:return "праздничная роща, средние террасы, экспедиции с причала, ещё два места досуга";
                case 3:return "ярмарка ткачей, все слои земли, работа до пяти клеток от берега, ещё два места досуга";
                case 4:return "ещё два места досуга и подготовка Праздника архипелага";
                default:return "";
            }
        }
        public string VenueLock(FestivalVenue v)
        {
            if(!Active || Stage<v.Stage) return "Откроется на этапе «"+Chapters[v.Stage]+"»";
            return Used<Slots ? "" : Stage<4 ? "Места заняты: "+Slots+" из "+Slots+". На новом этапе ещё два." : "Все восемь мест заняты.";
        }
        public string EarthLock(int c,int target)
        {
            if(!Active || Stage>=3) return "";
            int h=town.Land.Heights[c],high=Stage==0?2:Stage==1?5:8,low=Stage<2?1:-2;
            if(Math.Max(h,target)>high || Math.Min(h,target)<low) return "Этот слой откроется на этапе «"+Chapters[Stage+1]+"»";
            if(town.Lands.BaseH[c]<2 && town.Lands.CoastDist[c]>(Stage<2?1:3)) return "Дальше от берега можно работать на следующем этапе";
            return "";
        }
        public string FestivalGoal()
        {
            if(FestivalHeld)return "Над ратушей подняты флаги всех островов.";
            int lands=0;for(int k=1;k<town.Lands.Open.Length;k++)if(town.Lands.LandOpen(k))lands++;
            int wonders=(Known(0)?1:0)+(Known(1)?1:0)+(Known(2)?1:0);
            int venues=town.List.FindAll(b=>b.Done && !b.Ruin && Venue(b.T)!=null).Count;
            return "Земли "+lands+"/8  ·  памятники "+wonders+"/3  ·  места досуга "+Math.Min(venues,4)+"/4"
                +"  ·  еда "+Math.Min(town.Stock.Food,12)+"/12  ·  марки "+Math.Min(town.Stock.Seals,2)+"/2";   // step U484: the feast's own price too
        }
        public bool CanCelebrate => Active && !FestivalHeld && Stage==4 && Array.IndexOf(town.Lands.Open,false)<0 && Discoveries==7
            && town.List.FindAll(b=>b.Done && !b.Ruin && Venue(b.T)!=null).Count>=4 && town.Stock.Food>=12 && town.Stock.Seals>=2;
        public bool Celebrate()
        {
            if(!CanCelebrate)return false;
            town.Stock.Food-=12;town.Stock.Seals-=2;FestivalHeld=true;town.Version++;
            town.Folk?.StartFest(35);town.NotifyChapter("Праздник архипелага! На ратуше подняты флаги островов.");Reached?.Invoke(Milestones.FEAST);return true;
        }

        public int Batches(Building b,long now)
        {
            var v=b==null?null:Venue(b.T);
            if(v==null || !b.Done || b.Ruin || b.VenueSince<=0 || now<=b.VenueSince) return 0;
            return (int)Math.Min(3,(now-b.VenueSince)/(v.Minutes*60));
        }
        // step U705: how full the till is, in festivals, 0 to 3, with the part of the one that goes on
        public double Filled(Building b,long now)
        {
            var v=b==null?null:Venue(b.T);
            return v==null || !b.Done || b.Ruin || b.VenueSince<=0 ? 0 : Math.Max(0,Math.Min(3,(now-b.VenueSince)/(v.Minutes*60d)));
        }
        // step U458: leisure places whose till holds three festivals and earns nothing more until collected
        public int FullVenues(long now){int n=0;foreach(var b in town.List)if(Batches(b,now)>=3)n++;return n;}
        // step U464: what the leisure tills earned while the game was closed, and the note shown on return
        public int Waiting(long now){int sum=0;foreach(var b in town.List){var v=Venue(b.T);if(v!=null)sum+=Batches(b,now)*v.Coins*b.Lvl;}return sum;}
        // step U494: «1 ч 25 мин» once the settlement has an hour behind it
        public static string PlayTime(double seconds){int m=(int)(seconds/60);return m<60 ? m+" мин" : m/60+" ч "+m%60+" мин";}
        public static string CoinGen(int n) => n%10==1 && n%100!=11 ? "монеты" : "монет";   // step U485: «не хватает 1 монеты / 3 монет»
        public static string CoinWord(int n){int t=n%100,o=n%10;return t>=11&&t<=14 ? "монет" : o==1 ? "монета" : o>=2&&o<=4 ? "монеты" : "монет";}
        // step U486: the port bank's seals join the note on return
        public static string AwayNote(int coins,int full,int seals) => coins<=0 && seals<=0 ? "" : coins<=0 ? "Пока вас не было, в портовом банке готово марок: "+seals+". Заберите их у банка"
            : AwayNote(coins,full).Replace(". Заберите выручку", (seals>0 ? ", в банке марок: "+seals : "")+". Заберите выручку");
        public static string AwayNote(int coins,int full) => coins<=0 ? "" : "Пока вас не было, в кассах досуга набралось "+coins+" "+CoinWord(coins)+(full>0 ? (full==1 ? ", одна касса полна" : ", полных касс: "+full) : "")+". Заберите выручку во вкладке «Досуг»";
        public static string FullNote(int n) => n==0 ? "" : (n==1 ? "Касса одного места досуга полна" : "Кассы полны у "+n+" мест досуга")+": доход стоит, заберите выручку во вкладке «Досуг»";
        // step U459: how many coins a greyed-out campaign button still lacks, "" when there are enough
        public string CoinsShort(int need) => town.Stock.Coins>=need ? "" : " · не хватает "+(need-town.Stock.Coins);
        public int Collect(Building b)
        {
            if(b==null || !town.List.Contains(b))return 0;
            long now=town.NowSeconds();int n=Batches(b,now);if(n==0)return 0;
            var v=Venue(b.T);int coins=n*v.Coins*b.Lvl;town.Stock.Coins+=coins;
            if(v.Goods!="")town.Stock.Add(v.Goods,n*b.Lvl);
            b.VenueSince=n==3?now:b.VenueSince+n*v.Minutes*60;town.Version++;return coins;
        }
        // step U466: minutes until the next festival fills the till, 0 when it is full or not running
        public int NextIn(Building b,long now)
        {
            var v=b==null?null:Venue(b.T);
            if(v==null || !b.Done || b.Ruin || b.VenueSince<=0 || Batches(b,now)>=3) return 0;
            long per=v.Minutes*60L,left=per-Math.Max(0L,now-b.VenueSince)%per;
            return (int)Math.Ceiling(left/60d);
        }
        public string NextText(Building b,long now){int m=NextIn(b,now);return m>0 ? "Следующий праздник через "+m+" мин." : Batches(b,now)>=3 ? "Касса полна: доход стоит, заберите выручку." : "";}
        // step U465: «Забрать всё» empties every leisure till at once
        public int Ready(long now) => town.List.FindAll(b=>Batches(b,now)>0).Count;
        public int CollectAll(){int sum=0;foreach(var b in town.List.ToArray())if(Venue(b.T)!=null)sum+=Collect(b);return sum;}
        // step U508: a rewarded ad (stand-in for now) doubles what the tills hold; it counts against the daily ads
        public int CollectAllDoubled(){if(Waiting(town.NowSeconds())<=0 || !town.SpendAd())return 0;int got=CollectAll();town.Stock.Coins+=got;return 2*got;}
        public const int FestivalUpgrade=14;
        // step U468: the Досуг list marks upgraded places and those the coins can upgrade now
        public static string LevelTag(int lvl,int coins) => lvl>=2 ? " · ×2" : coins>=FestivalUpgrade ? " · можно улучшить" : "";
        public bool Improve(Building b)
        {
            if(b==null || !town.List.Contains(b) || Venue(b.T)==null || !b.Done || b.Ruin || b.Lvl!=1 || town.Stock.Coins<FestivalUpgrade)return false;
            Collect(b);town.Stock.Coins-=FestivalUpgrade;b.Lvl=2;b.VenueSince=town.NowSeconds();town.Version++;return true;
        }
        public bool BuyTimber()
        {
            if(town.Stock.Coins<5 || town.Stock.Wood+5>town.StoreCap())return false;
            town.Stock.Coins-=5;town.Stock.Wood+=5;town.Version++;return true;
        }
        public bool Known(int w) => (Discoveries&(1<<w))!=0;
        // step U470: the voyages tab says which monuments can be studied now
        public int KnownCount{get{int n=0;for(int w=0;w<Wonders.Length;w++)if(Known(w))n++;return n;}}
        public string WonderTag(int w) => Known(w) ? " · изучено" : !town.Lands.LandOpen(Wonders[w].Region) ? "" : CanStudy(w) ? " · можно исследовать" : " · нужно "+Wonders[w].Fee+" монет";
        public bool CanStudy(int w) => Active && w>=0 && w<Wonders.Length && town.Lands.LandOpen(Wonders[w].Region) && !Known(w) && town.Stock.Coins>=Wonders[w].Fee;
        public bool Study(int w)
        {
            if(!CanStudy(w))return false;
            var site=Wonders[w];town.Stock.Coins+=site.Prize-site.Fee;town.Stock.Seals+=site.Marks;town.Stock.Amber+=AmberShop.WonderAmber;
            Discoveries|=1<<w;town.Version++;return true;
        }
        public static int WonderAt(int x,int z) => Array.FindIndex(Wonders,w=>Math.Abs(w.X-x)<=1 && Math.Abs(w.Z-z)<=1);
        public bool Regional(string kind,int i,int j)
        {
            if(!Active || !(Venue(kind)!=null || kind=="house" || kind=="bayForest" || kind=="bayStone" || kind=="bayAttic" || kind=="bayForest2" || kind=="bayStone2"))return false;
            int k=town.Land.Region[town.Land.Idx(i,j)];return k!=0 && town.Lands.LandOpen(k);
        }
        // step U490: the islands tab counts each open land's finished houses
        public int HousesOn(int region){int n=0;foreach(var b in town.List)if(b.T=="house" && b.Done && town.Land.Inb(b.I,b.J) && town.Land.Region[town.Land.Idx(b.I,b.J)]==region)n++;return n;}
        // step U491: and the building sites standing there
        public int SitesOn(int region){int n=0;foreach(var b in town.List)if(!b.Done && !b.Ruin && town.Land.Inb(b.I,b.J) && town.Land.Region[town.Land.Idx(b.I,b.J)]==region)n++;return n;}
        public Building FirstSite(int region) => town.List.Find(b=>!b.Done && !b.Ruin && town.Land.Inb(b.I,b.J) && town.Land.Region[town.Land.Idx(b.I,b.J)]==region);   // step U492
        public string LandTag(int region){int s=SitesOn(region);return " · домов: "+HousesOn(region)+(s>0?" · строится: "+s:"");}
        public bool FindPlot(int region,out int x,out int z)
        {
            x=z=-1;if(region<1 || region>8 || !town.Lands.LandOpen(region))return false;
            var centre=Voyage.LANDS[region];var reach=town.Reach();
            int cx=(int)centre.Cx,cz=(int)centre.Cz;
            for(int radius=0;radius<Math.Max(town.Land.W,town.Land.H);radius++)
                for(int dz=-radius;dz<=radius;dz++) for(int dx=-radius;dx<=radius;dx++)
                {
                    if(Math.Abs(dx)!=radius && Math.Abs(dz)!=radius)continue;
                    int i=cx+dx,j=cz+dz;
                    if(!town.Land.Inb(i,j) || town.Land.Region[town.Land.Idx(i,j)]!=region)continue;
                    if(town.PlaceCheck(i,j,"house",reach)!="")continue;
                    x=i;z=j;return true;
                }
            return false;
        }
        public void TickCrews(double dt)
        {
            if(!Active || dt<=0)return;
            town.TickClocks();   // step U499
            foreach(var b in town.List) if(!b.Done && b.LocalCrew && town.AddWork(b,Math.Min(dt,1))) town.Finish(b);
        }
    }
}
