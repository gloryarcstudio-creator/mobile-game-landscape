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

        readonly float[] campaignHigh=new float[4];   // how high the words of a tab are
        void DrawCampaign(float left,float right,float top,float bottom,float u)
        {
            if(Event.current.type==EventType.Repaint) ChartWork();   // step U827: the map is ready before its tab is opened
            var full=new Rect(0,0,Screen.width,Screen.height);drawn.Add(full);
            Shade(full,.14f,.22f,.23f,.65f);
            float w=Mathf.Min(right-left,650*u),h=Mathf.Min(bottom-top-34*u,ROOMY*u);if(campaignTab!=2&&campaignHigh[campaignTab]>0&&Pictured) h=Mathf.Min(h,campaignHigh[campaignTab]+(46+46+10+22)*u);   // step U732: no higher than what it says
            var panel=new Rect((left+right-w)/2,SheetTop(top,bottom,h,u,ROOMY*u),w,h);IslandUI.Lay(panel, box);
            var town=View.Sites;var campaign=town.Campaign;
            float x=panel.x+15*u,y=panel.y+10*u,iw=w-30*u;
            GUI.Label(new Rect(x,y,iw-190*u,34*u),IslandCampaign.Chapters[campaign.Stage]+(campaign.Stage>0?" · этап "+campaign.Stage+" из 4":""),titleBeside);   // step U473
            if(GUI.Button(new Rect(panel.xMax-102*u,y,87*u,36*u),"Закрыть",btn)) campaignOpen=false;
            if(GUI.Button(new Rect(panel.xMax-195*u,y,87*u,36*u),"Журнал",btn)) { campaignOpen=false;OpenJournal(); }   // step U708: on every tab, not at the end of one
            y+=46*u;int fullTills=campaign.FullVenues(town.NowSeconds());string[] tabs={"Поселение",fullTills>0?"Досуг · "+fullTills+" полн.":"Досуг","Острова","Жители"};float tabW=(iw-18*u)/4;
            for(int at=0;at<tabs.Length;at++)
            {
                int i=at==0?0:at==1?3:at-1;   // step U855: the residents beside the settlement
                if(GUI.Button(new Rect(x+at*(tabW+6*u),y,tabW,38*u),tabs[i],i==campaignTab?btnOn:btn) && i!=campaignTab)
                { campaignTab=i;campaignScroll=Vector2.zero;selectedWonder=-1;chartLand=-1;chartKey=""; }
            }
            y+=46*u;
            var scroll=new Rect(x,y,iw,panel.yMax-y-12*u);
            if(campaignTab==2) {ChartMap(scroll,u,out float chartW);chartW+=14*u;scroll=new Rect(scroll.x+chartW,scroll.y,scroll.width-chartW,scroll.height);}   // step U704
            float contentWidth=campaignHigh[campaignTab]>0?Inner(scroll,campaignHigh[campaignTab],u):scroll.width-20*u;
            // Layout computes the actual height of wrapped labels, available buttons and narrow-screen content.
            Draw(scroll,ref campaignScroll,0,99999*u);   // step U671; the list clamps itself
            GUILayout.BeginArea(scroll);campaignScroll=GUILayout.BeginScrollView(campaignScroll);
            void Line(string text,bool bold=false) { var s=bold?headStyle:label;GUILayout.Label(text,s,GUILayout.Width(contentWidth-s.margin.horizontal)); }
            bool Action(string text,bool enabled=true)
            {
                bool was=GUI.enabled;GUI.enabled=was&&enabled;
                bool hit=GUILayout.Button(text,btn,GUILayout.MinHeight(38*u),GUILayout.Width(contentWidth-btn.margin.horizontal));GUI.enabled=was;return hit;
            }
            if(campaignTab==0)
            {
                AimsTab(contentWidth,u,Line,Action);   // step U706
            }
            else if(campaignTab==3) RosterTab(contentWidth,u);   // step U855
            else if(campaignTab==1)
            {
                LeisureTab(contentWidth,u,Line,Action);
            }
            else
            {
                IslandsTab(contentWidth,u);
            }
            var end=GUILayoutUtility.GetRect(1,1);if(Event.current.type==EventType.Repaint) campaignHigh[campaignTab]=end.yMax;
            GUILayout.EndScrollView();GUILayout.EndArea();
        }
    }
}
