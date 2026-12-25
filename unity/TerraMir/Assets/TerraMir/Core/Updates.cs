// Step U844: «Что нового»: what has been added to the game, the newest first. After an update the sheet opens by itself with what the player has not seen yet; the menu has it at any time.
// A row is a picture (as in Core/HowTo; «&» and a digit: one of the old places), a name, a few words and what its button leads to.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Updates
    {
        public enum Go { None, Menu, Photo, Chart, How, Build, Journal, Finds }
        public struct Row { public int Since; public string Pic, Name, Words, Act; public Go To; public bool Phone; }      // Since: the version that brought it; Phone: only where the phone can do it
        public const int MOST = 6;                              // so many at once after an update

        static Row New(int since, string pic, string name, string words, Go to = Go.None, string act = "", bool phone = false) => new Row { Since = since, Pic = pic, Name = name, Words = words, To = to, Act = act, Phone = phone };
        public static readonly Row[] Rows =
        {
            New(857, "@path", "Новые дорожки", "Кирпич, доски, булыжник и гравий. Проведите по готовой дорожке, чтобы сменить её вид.", Go.Build, "К стройке"),
            New(856, "@brush", "Краска для домов", "В карточке дома или мастерской нажмите «Покрасить»: у стен и крыши свои цвета. Это бесплатно."),
            New(855, "@people", "Все жители в списке", "Во вкладке «Жители» видно, кто чем занят. Коснитесь человека, чтобы найти его, или дайте ему работу."),
            New(854, "@look", "Имя и наряд", "Коснитесь жителя: ему можно дать имя, причёску, шляпу, одежду и цвета. Детям тоже."),
            New(853, "@look", "Что делать дальше", "После праздника карточка «Следующий шаг» ведёт к целям, тайнам островов и делам поселения."),
            New(852, "@card", "Открытка в финале", "Когда все цели выполнены, игра покажет открытку поселения и всё, чего вы добились."),
            New(851, "@bridge", "Мосты и лестницы", "Выберите инструмент и коснитесь светлой клетки: мост или лестница встанут сами."),
            New(850, "@undo", "Отмена стройки", "В карточке стройки есть «Отменить»: все материалы вернутся. Там же стройку можно перенести."),
            New(849, "@left", "Жесты", "Двумя пальцами карту можно повернуть. Новое здание ведите пальцем, а карта при этом двигается как обычно."),
            New(848, "@large", "Крупный вид", "Буквы и кнопки стали крупнее на телефонах с мелким экраном. Вернуть прежний вид можно в меню."),
            New(847, "@move", "Перенос зданий", "Коснитесь готового здания и нажмите «Перенести». Светлые клетки покажут, где ему хватит места."),
            New(846, "@sound", "Звуки работы", "Приблизьте камеру: у стройки слышны молотки, в лесу топор, у костра треск, а в горах ручей."),
            New(845, "@people", "Лица в карточках", "Карточка дома показывает жильцов, карточка мастерской работников. Коснитесь лица, чтобы узнать о жителе."),
            New(844, "@feel", "Отклик телефона", "Кнопки и стройка отвечают пальцу лёгким толчком. Выключить его можно в меню.", Go.Menu, "В меню", true),
            New(843, "&3", "Мастера у древних мест", "Пока место восстанавливают, там стучат, пилят и носят доски. В готовое место приходят гости."),
            New(842, "@camera", "Снимок долины", "Выберите рамку, включите вечерний свет и сохраните открытку в галерею телефона.", Go.Photo, "Снять"),
            New(841, "&0", "Тайны архипелага", "На разных землях стоят семь древних мест. За восстановленное жители дарят украшения и чертежи.", Go.Chart, "На карту"),
            New(840, "@help", "Правила игры", "Короткие подсказки собраны в меню. Там же можно перенести поселение на другой телефон.", Go.How, "Открыть"),
            New(839, "house", "Что можно построить", "Игра говорит, когда открылось новое здание, а число на кнопке «Стройка» напоминает о них.", Go.Build, "Стройка"),
            New(838, "mailbox", "Дела с подсказкой", "Рядом с каждым делом в журнале есть кнопка «Показать» или слова о том, чего не хватает.", Go.Journal, "Журнал"),
            New(837, "%00", "Находки с картинками", "Все находки жителей нарисованы в журнале, а ненайденные видны тенью.", Go.Finds, "Открыть"),
            New(829, "@eye", "Сообщения с глазом", "Коснитесь такого сообщения вверху, и игра покажет, о ком оно.")
        };

        // «U844» is 844
        public static int Number(string cycle) { int n = 0; foreach (char c in cycle ?? "") if (c >= '0' && c <= '9') n = n * 10 + c - '0'; return n; }
        // what has come after that version, the newest first
        public static List<Row> After(int seen, bool phone, int most = 99)
        {
            var r = new List<Row>(); foreach (var row in Rows) if (row.Since > seen && (phone || !row.Phone) && r.Count < most) r.Add(row); return r;
        }
    }
}
