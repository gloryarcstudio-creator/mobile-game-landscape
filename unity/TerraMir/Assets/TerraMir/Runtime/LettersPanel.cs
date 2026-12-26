// Step U896: the letters of the neighbouring islands (Core/Neighbours) as the journal's fourth tab: what each asks for, the boat under way, the answer and how far the next present is.
using System.Collections.Generic;
using System.Linq;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        Neighbours Mail => View.Sites?.Campaign.Letters;
        bool Post => Mail != null && Mail.Open;
        void OpenLetters() { OpenJournal(); jTab = 3; }
        string MailNews(int k) => Mail.State[k] == Neighbours.BACK ? "Лодка вернулась из " + Neighbours.LIST[k].From + " с ответом" : "Письмо в журнале: " + Mail.Wants(k);

        void LetterCards(float wide, float view, float u, ref float y)
        {
            var m = Mail; int Rank(int k) => m.State[k] == Neighbours.BACK ? 0 : m.State[k] == Neighbours.ASKS ? m.Lack(k) == "" ? 1 : 2 : 3;
            foreach (int k in Enumerable.Range(0, Neighbours.LIST.Length).OrderBy(Rank))
            {
                var who = Neighbours.LIST[k]; int st = m.State[k]; string lack = st == Neighbours.ASKS ? m.Lack(k) : "", ahead = st == Neighbours.BACK ? "" : m.Ahead(k), left = Construction.LeftText(Mathf.Max(60, m.Left(k)));
                string says = st == Neighbours.ASKS ? "«" + m.Of(k).Says + "»\n" + char.ToUpper(who.Who[0]) + who.Who.Substring(1) + ". Нужно: " + m.Goods(k) + (lack != "" ? ". Не хватает: " + lack : "") : st == Neighbours.AWAY ? "Лодка с грузом в пути. Вернётся через " + left : st == Neighbours.BACK ? "Лодка вернулась с ответом" + (m.Gift(k) ? " и подарком" : "") : "Писем пока нет. Следующее придёт через " + left;
                string act = st == Neighbours.BACK ? "Прочесть" : st == Neighbours.ASKS && lack == "" ? "Отправить" : "";
                if (!Card(ref y, wide, view, u, who.Pic, who.Name + (m.Friendship[k] > 0 ? " · дружба " + m.Friendship[k] : ""), says + (ahead != "" ? "\n" + char.ToUpper(ahead[0]) + ahead.Substring(1) : ""), ahead != "" || m.Gift(k) ? (float)m.Part(k) : -1, act, false)) continue;
                if (st == Neighbours.ASKS) { if (m.Send(k)) { SoundView.Now?.Sounds.Coin(); View.SaveNow(); Toast("Груз на борту: лодка вернётся через " + Construction.LeftText(m.Left(k)), false); } return; }
                string answer = m.Take(k, out var came); if (answer == null) return; SoundView.Now?.Sounds.Hello(); View.SaveNow();
                printKeys = came?.ConvertAll(q => Souvenirs.LIST[q].Key); answer = who.Name + ": «" + answer + "»" + (came != null ? " С ответом пришёл подарок: «" + Souvenirs.LIST[came[came.Count - 1]].Name + "»" : ""); printSaid = came != null ? answer : null;
                if (came != null) journalOpen = false; Toast(answer, false, came != null ? 9 : 6); return;
            }
        }
    }
}
