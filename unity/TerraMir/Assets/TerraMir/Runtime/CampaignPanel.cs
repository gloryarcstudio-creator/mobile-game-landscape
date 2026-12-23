using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool campaignOpen;
        int campaignTab, selectedWonder=-1;
        Vector2 campaignScroll;

        void OpenCampaign(int tab)
        {
            campaignOpen=true;campaignTab=tab;campaignScroll=Vector2.zero;chartLand=-1;chartKey="";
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
                { campaignTab=i;campaignScroll=Vector2.zero;selectedWonder=-1;chartLand=-1;chartKey=""; }
            y+=46*u;
            var scroll=new Rect(x,y,iw,panel.yMax-y-12*u);
            if(campaignTab==2) {ChartMap(scroll,u,out float chartW);chartW+=14*u;scroll=new Rect(scroll.x+chartW,scroll.y,scroll.width-chartW,scroll.height);}   // step U704
            float contentWidth=scroll.width-20*u;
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
                LeisureTab(contentWidth,u,Line,Action);
            }
            else
            {
                IslandsTab(contentWidth,u,Line,Action);
            }
            GUILayout.EndScrollView();GUILayout.EndArea();
        }
    }
}
