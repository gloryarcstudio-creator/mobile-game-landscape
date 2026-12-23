using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool campaignOpen;
        int campaignTab, selectedWonder=-1;
        Building venueSelected;
        Vector2 campaignScroll;

        void OpenCampaign(int tab)
        {
            campaignOpen=true;campaignTab=tab;campaignScroll=Vector2.zero;
            stocksOpen=settingsOpen=journalOpen=false;
        }

        void DrawCampaign(float left,float right,float top,float bottom,float u)
        {
            var full=new Rect(0,0,Screen.width,Screen.height);drawn.Add(full);
            var col=GUI.color;GUI.color=new Color(.14f,.22f,.23f,.65f);GUI.DrawTexture(full,Texture2D.whiteTexture);GUI.color=col;
            float w=Mathf.Min(right-left,650*u),h=Mathf.Min(bottom-top-34*u,510*u);
            var panel=new Rect((left+right-w)/2,top+30*u,w,h);GUI.Box(panel,GUIContent.none,box);
            var town=View.Sites;var campaign=town.Campaign;
            float x=panel.x+15*u,y=panel.y+10*u,iw=w-30*u;
            GUI.Label(new Rect(x,y,iw-98*u,34*u),IslandCampaign.Chapters[campaign.Stage]+(campaign.Stage>0?" · этап "+campaign.Stage+" из 4":""),labelBold);   // step U473
            if(GUI.Button(new Rect(panel.xMax-102*u,y,87*u,36*u),"Закрыть",btn)) campaignOpen=false;
            y+=46*u;int fullTills=campaign.FullVenues(town.NowSeconds());string[] tabs={"Поселение",fullTills>0?"Досуг · "+fullTills+" полн.":"Досуг","Острова"};float tabW=(iw-12*u)/3;
            for(int i=0;i<tabs.Length;i++)
                if(GUI.Button(new Rect(x+i*(tabW+6*u),y,tabW,38*u),tabs[i],i==campaignTab?btnOn:btn) && i!=campaignTab)
                { campaignTab=i;campaignScroll=Vector2.zero;selectedWonder=-1;venueSelected=null; }
            y+=46*u;
            var scroll=new Rect(x,y,iw,panel.yMax-y-12*u);
            float contentWidth=iw-20*u;
            // Layout computes the actual height of wrapped labels, available buttons and narrow-screen content.
            Draw(scroll,ref campaignScroll,0,99999*u);   // step U671; the list clamps itself
            GUILayout.BeginArea(scroll);campaignScroll=GUILayout.BeginScrollView(campaignScroll);
            void Line(string text,bool bold=false) { GUILayout.Label(text,bold?headStyle:label,GUILayout.Width(contentWidth)); }
            bool Action(string text,bool enabled=true)
            {
                bool was=GUI.enabled;GUI.enabled=was&&enabled;
                bool hit=GUILayout.Button(text,btn,GUILayout.MinHeight(38*u),GUILayout.Width(contentWidth));GUI.enabled=was;return hit;
            }
            if(campaignTab==0)
            {
                Line("Следующая цель",true);Line(campaign.NextGoal);string miss=campaign.Missing();if(miss.Length>0)Line(miss);if(fullTills>0)Line(IslandCampaign.FullNote(fullTills));
                if(campaign.Stage<4)Line("Следующий этап откроет: "+IslandCampaign.Unlocks(campaign.Stage+1));   // step U473
                Line("Жилых домов: "+town.HouseN()+"   ·   Мест досуга: "+campaign.Used+" из "+campaign.Slots);
                Line("Жителей: "+View.Folk.People.Count+"   ·   свободных: "+View.Folk.FreeFolk());   // step U493: who can build and work
                Line("Время в поселении: "+IslandCampaign.PlayTime(View.Folk.Journal.PlayT));   // step U494
                Line("Работа с землёй",true);
                string[] terrain={"Доступна кромка мелководья. Первый дом откроет низкие террасы.","Низкие террасы и ближайшая кромка воды.","Средние террасы и три клетки от естественного берега.","Все слои и до пяти клеток от берега."};
                Line(terrain[Mathf.Min(3,campaign.Stage)]);
                if(campaign.Stage==4) {
                    Line("Праздник архипелага",true);Line(campaign.FestivalGoal());
                    if(!campaign.FestivalHeld && Action("Устроить праздник · 12 еды и 2 марки",campaign.CanCelebrate) && campaign.Celebrate())View.SaveNow();
                }
                if(Action("Открыть журнал заданий")){campaignOpen=false;OpenJournal();}
            }
            else if(campaignTab==1)
            {
                Line("Места досуга: "+campaign.Used+" из "+campaign.Slots,true);
                Line("Каждый этап даёт ещё два места. Касса каждого здания вмещает три праздника.");
                long tillNow=town.NowSeconds();int readyTills=campaign.Ready(tillNow),readyCoins=campaign.Waiting(tillNow);   // step U465
                if(readyTills>=2 && Action("Забрать всё · "+readyCoins+" "+IslandCampaign.CoinWord(readyCoins)+" из "+readyTills+" касс")){int got=campaign.CollectAll();View.SaveNow();Toast("Выручка собрана: +"+got+" "+IslandCampaign.CoinWord(got),false,2.6f);}
                if(readyCoins>0 && Action("Забрать ×2 за рекламу · +"+2*readyCoins+" · "+town.AdsLeft+" из "+Construction.AdsPerDay,town.AdsLeft>0)){int got=campaign.CollectAllDoubled();if(got>0){View.SaveNow();Toast("Выручка удвоена: +"+got+" "+IslandCampaign.CoinWord(got),false,2.6f);}}
                if(venueSelected!=null && (!town.List.Contains(venueSelected) || !venueSelected.Done))venueSelected=null;
                if(venueSelected!=null)
                {
                    var v=IslandCampaign.Venue(venueSelected.T);int n=campaign.Batches(venueSelected,town.NowSeconds());
                    Line(v.Name,true);{string nextFest=campaign.NextText(venueSelected,town.NowSeconds());if(nextFest.Length>0)Line(nextFest);}   // step U466
                    Line("За праздник: "+(v.Coins*venueSelected.Lvl)+" "+IslandCampaign.CoinWord(v.Coins*venueSelected.Lvl)+(v.Goods!=""?" и "+venueSelected.Lvl+" ("+v.GoodsName+")":"")+". Период: "+v.Minutes+" мин.");
                    if(Action("Забрать "+(n*v.Coins*venueSelected.Lvl)+" "+IslandCampaign.CoinWord(n*v.Coins*venueSelected.Lvl),n>0)){int got=campaign.Collect(venueSelected);View.SaveNow();if(got>0)Toast("Выручка: +"+got+" "+IslandCampaign.CoinWord(got),false,2.6f);}   // step U479
                    if(venueSelected.Lvl==1 && Action("Улучшить за 14 монет · удвоить доход"+campaign.CoinsShort(14),town.Stock.Coins>=14)){if(campaign.Improve(venueSelected)){View.SaveNow();Toast(IslandCampaign.Venue(venueSelected.T).Name+": доход удвоен",false,3f);}}   // step U479
                    if(Action("Показать постройку")){campaignOpen=false;Rig.FlyTo(venueSelected.I+1,venueSelected.J+1,18);}
                    GUILayout.Space(10*u);
                }
                foreach(var b in town.List) {
                    var v=IslandCampaign.Venue(b.T);if(v==null || !b.Done || b==venueSelected) continue;
                    int tb=campaign.Batches(b,town.NowSeconds());if(Action(v.Name+" · в кассе "+tb+" из 3"+(tb>=3?" · полна":"")+IslandCampaign.LevelTag(b.Lvl,town.Stock.Coins))) {venueSelected=b;campaignScroll=Vector2.zero;}
                }
                foreach(var v in IslandCampaign.Venues){
                    string why=campaign.VenueLock(v);Line(v.Name+" · "+v.Offer);
                    if(why.Length==0) {
                        if(Action("Построить · "+Construction.CostText(v.Key)+(town.ShortText(v.Key) is var lack && lack.Length>0 ? " · "+lack : ""))) {campaignOpen=false;SetEarth(false);clearMode=false;SetBuild(true);buildTab=BuildTab.Town;ChooseKind(v.Key);}
                    } else Line(why);
                }
            }
            else
            {
                var voyage=View.Voyage;int next=voyage.NextLand();
                if(selectedWonder>=0)
                {
                    int id=selectedWonder;var site=IslandCampaign.Wonders[id];Line(site.Name,true);
                    if(campaign.Known(id))Line(site.Story);
                    else if(View.Lands.LandOpen(site.Region)) {
                        Line("Снарядить исследователей за "+site.Fee+" монет. Награда: "+site.Prize+" монет и портовых марок: "+site.Marks+".");
                        if(Action("Исследовать · "+site.Fee+" монет"+campaign.CoinsShort(site.Fee),campaign.CanStudy(id)) && campaign.Study(id)){View.SaveNow();Toast(site.Story+" Награда: +"+site.Prize+" "+IslandCampaign.CoinWord(site.Prize)+(site.Marks>0?", марок +"+site.Marks:"")+", янтарь +"+AmberShop.WonderAmber+".",false,6.5f);}   // step U495
                    } else Line("Сначала откройте территорию «"+Voyage.LANDS[site.Region].Name+"».");
                    if(View.Lands.LandOpen(site.Region) && Action("Показать памятник")) {campaignOpen=false;Rig.FlyTo(site.X+.5f,site.Z+.5f,15);}
                    GUILayout.Space(10*u);
                }
                Line("Изучено памятников: "+campaign.KnownCount+" из "+IslandCampaign.Wonders.Length);   // step U470
                if(voyage.BoatLine()!="") Line(voyage.BoatLine(),true);   // steps U497, U514
                if(voyage.Exploring) {   // step U700: the exploring goes by the clock, sped up as a building site is
                    if(Action("Открыть сейчас · "+voyage.SkipCost+" "+IslandCampaign.CoinWord(voyage.SkipCost)+campaign.CoinsShort(voyage.SkipCost),voyage.CanSkip) && voyage.Skip()) {campaignOpen=false;View.SaveNow();}
                    if(Action("Реклама: −30 мин · "+View.Sites.AdsLeft+" из "+Construction.AdsPerDay,View.Sites.AdsLeft>0) && voyage.AdBoost()) {View.SaveNow();Toast("Разведка ускорена на 30 минут",false);}
                }
                foreach(int k in Voyage.ORDER) {
                    bool open=View.Lands.LandOpen(k);Line(Voyage.LANDS[k].Name+(open?" · открыто"+campaign.LandTag(k):k==next?" · следующий берег":" · за облаками"),true);
                    if(open) {
                        if(Action("Посмотреть остров")){campaignOpen=false;Rig.FlyTo((float)Voyage.LANDS[k].Cx,(float)Voyage.LANDS[k].Cz,29);}
                        var landSite=campaign.FirstSite(k);   // step U492: one tap to the land's building site
                        if(landSite!=null && Action("Показать стройку")){campaignOpen=false;Rig.FlyTo(landSite.I+1,landSite.J+1,18);}
                        if(Action("Выбрать участок для дома")){
                            if(campaign.FindPlot(k,out int hx,out int hz))
                            {
                                campaignOpen=false;SetEarth(false);clearMode=false;SetBuild(true);buildTab=BuildTab.Homes;
                                placeKind="house";SetHouse(hx+1,hz+1);Rig.FlyTo(hx+1,hz+1,19);
                            }
                            else Toast("Свободной площадки сейчас нет. Подготовьте ровный участок 2×2.",true,4f);
                        }
                    } else if(k==next) {
                        string why=voyage.CharterReason(k);
                        if(why!="")Line(why);
                        if(Action("Отправить лодку · "+voyage.Fare(k)+" монет и 4 еды"+(Pace.Trip(k,true)>0?" · разведка "+Construction.LeftText(Pace.Trip(k,true)):""),why=="")) {
                            string error=voyage.SendCharter(k);if(error==""){campaignOpen=false;View.SaveNow();Toast("Лодка отправилась к берегу «"+Voyage.LANDS[k].Name+"»"+(voyage.LeftSeconds>0?". Разведка займёт "+Construction.LeftText(voyage.LeftSeconds):""),false,4f);   /* step U496 */}else Toast(error,true,4f);
                        }
                    }
                    for(int i=0;i<IslandCampaign.Wonders.Length;i++) if(IslandCampaign.Wonders[i].Region==k && Action(IslandCampaign.Wonders[i].Name+campaign.WonderTag(i))) {selectedWonder=i;campaignScroll=Vector2.zero;}
                }
            }
            GUILayout.EndScrollView();GUILayout.EndArea();
        }
    }
}
