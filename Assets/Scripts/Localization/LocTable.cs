using System.Collections.Generic;

// All game texts in three languages: English, Russian, Kazakh.
// Scene texts are found by their old text (any language or an alias), code asks by key: Loc.T("score").
public static class LocTable
{
    public class Entry
    {
        public string[] text;      // [0] en, [1] ru, [2] kk
        public string[] aliases;   // old spellings that are still in the scenes
    }

    public static readonly Dictionary<string, Entry> Entries = new Dictionary<string, Entry>();

    static void Add(string key, string en, string ru, string kk, params string[] aliases)
    {
        Entries[key] = new Entry { text = new[] { en, ru, kk }, aliases = aliases };
    }

    static LocTable()
    {
        Add("start", "Start",
            "Играть",
            "Бастау");
        Add("settings", "Settings",
            "Настройки",
            "Баптаулар");
        Add("quit", "Quit",
            "Выход",
            "Шығу");
        Add("back", "Back",
            "Назад",
            "Артқа");
        Add("close", "Close",
            "Закрыть",
            "Жабу");
        Add("restart", "Restart",
            "Заново",
            "Қайта");
        Add("music_volume", "Music Volume",
            "Громкость музыки",
            "Музыка дыбысы");
        Add("jump", "Jump",
            "Прыжок",
            "Секіру");
        Add("fire", "Fire",
            "Огонь",
            "Ату");
        Add("save_damaged_short", "Save file was damaged",
            "Файл сохранения повреждён",
            "Сақтау файлы бүлінген");
        Add("hello", "Hi!",
            "Привет!",
            "Сәлем!");
        Add("tap_continue", "Tap the screen to continue",
            "Нажми на экран, чтобы продолжить",
            "Жалғастыру үшін экранды бас");
        Add("next_level_title", "Next level!",
            "Следующий уровень!",
            "Келесі деңгей!");
        Add("final_level_title", "Final level!",
            "Последний уровень!",
            "Соңғы деңгей!");
        Add("story_1", "My name is Miras. I am 6 years old.\n\nIn this game you will help me beat my fears.\n\nOn the first level, run away from the fox and collect all the apples.",
            "Меня зовут Мирас. Мне 6 лет.\n\nВ этой игре ты поможешь мне победить мои страхи.\n\nНа первом уровне убегай от лисы и собери все яблоки.",
            "Менің атым Мирас. Менің\nжасым 6-да.\n\nСен маған бұл ойында өз\nқорқыныштарымды жеңуге\nкөмектесетін боласың.\n\nБірінші деңгейде түлкіден қашып, бүкіл алмаларды\nжинау керек.",
            "Менің атым Мирас. Менің\nжасым 6-да.\n\nСен маған бұл ойында өз\nқорқыныштарымды жеңуге\nкөмектесетін боласын.\n\nБірінші деңгейде түлкіден қашып, бүкіл алмаларды\nжинау керек.");
        Add("story_2", "Drink every bowl of Grandma's tea and jump over the chests to beat the fear of heights.\n\nThere is a door at the end of the level - reach it.",
            "Выпей каждую пиалу бабушкиного чая и прыгай по сундукам, чтобы победить страх высоты.\n\nВ конце уровня есть дверь - доберись до неё.",
            "Әжемнің әр кесесін ішіп, биіктіктен қорқуды жеңу үшін сандықтардың үстінен секіру керек.\n\nДеңгейдің соңында есік болады, соған дейін жет.",
            "Әжемнің әр кесесің ішіп,биіктіктен қорқуды жеңу үшін сандықтардың үстінен секіру керек.\n\nДеңгейдің сонында есік болады, соған дейін жет. ");
        Add("story_3", "On this level you must beat one of my biggest fears - the doctor.\n\nHe may throw syringes. Dodge them as best you can.",
            "На этом уровне нужно победить один из моих главных страхов - врача.\n\nОн может бросать уколы. Уворачивайся от них, как можешь.",
            "Бұл деңгейде менің ең басты қорқыныштарымның бірі - дәрігерден жеңу керек. \n\nОл уколдарды салуы мүмкін. Олардан мүмкіндігінше қаш.");
        Add("story_4", "On this level, watch out for the dangerous animals that live in the wide Saryarka steppe.\n\nCollect all the branches and get home to the yurt safe and sound.",
            "А на этом уровне берегись опасных зверей, которые живут в широкой степи Сарыарки.\n\nСобери все ветки и доберись до юрты целым и невредимым.",
            "Ал осы деңгейде саған сарыарқаның сай даласында тұратын, қауіпті жануарлардан сақтану керек.\n\nБүкіл бұтақтарды жинап, киіз үйге аман есен жет.");
        Add("level_n", "Level {0}",
            "Уровень {0}",
            "{0}-деңгей");
        Add("goal_yurt", "Reach the yurt",
            "Доберись до юрты",
            "Киіз үйге жет");
        Add("score", "Score: {0}",
            "Очки: {0}",
            "Ұпай: {0}");
        Add("best", "Best: {0}",
            "Рекорд: {0}",
            "Рекорд: {0}");
        Add("new_best", "NEW BEST!",
            "НОВЫЙ РЕКОРД!",
            "ЖАҢА РЕКОРД!");
        Add("no_progress", "There is no progress yet.",
            "Прогресса пока нет.",
            "Әзірге прогресс жоқ.");
        Add("reset_warning", "Levels 2-{0} will be locked again\nand all best scores will be deleted.\nThis cannot be undone.",
            "Уровни 2-{0} снова закроются,\nа все рекорды удалятся.\nЭто нельзя отменить.",
            "2-{0} деңгейлер қайта жабылады,\nал барлық рекордтар өшеді.\nБұны қайтару мүмкін емес.");
        Add("save_damaged", "Save file was damaged.\nProgress was reset.",
            "Файл сохранения повреждён.\nПрогресс сброшен.",
            "Сақтау файлы бүлінген.\nПрогресс тазартылды.");
        Add("costume_0", "Blue chapan",
            "Синий чапан",
            "Көк шапан");
        Add("costume_1", "Red chapan",
            "Красный чапан",
            "Қызыл шапан");
        Add("costume_2", "Green chapan",
            "Зелёный чапан",
            "Жасыл шапан");
        Add("costume_3", "Purple chapan",
            "Фиолетовый чапан",
            "Күлгін шапан");
        Add("costume_locked", "Watch a short ad to unlock",
            "Посмотри короткую рекламу, чтобы открыть",
            "Ашу үшін қысқа жарнама көр");
        Add("ad_loading", "Ad is loading...",
            "Реклама загружается...",
            "Жарнама жүктелуде...");
        Add("costume_unlocked", "New costume!",
            "Новый костюм!",
            "Жаңа киім!");
        Add("privacy_info",
            "Bala keeps your progress only on this phone. The ads come from Google AdMob.\n\nPRIVACY - read our privacy policy.\nCONSENT - change your choice about personalised ads.",
            "Bala хранит прогресс только на этом телефоне. Рекламу показывает Google AdMob.\n\nПРИВАТНОСТЬ - наша политика конфиденциальности.\nСОГЛАСИЕ - изменить выбор о персональной рекламе.",
            "Bala прогресті тек осы телефонда сақтайды. Жарнаманы Google AdMob көрсетеді.\n\nҚҰПИЯЛЫЛЫҚ - құпиялылық саясатымыз.\nКЕЛІСІМ - жеке жарнама туралы таңдауды өзгерту.");
        Add("consent_not_needed", "Your region needs no consent form.", "В вашем регионе согласие не нужно.", "Сіздің аймақта келісім қажет емес.");
        Add("costume_locked_many", "Unlock with {0} ads: {1}/{0}",
            "Открой за {0} рекламы: {1}/{0}",
            "{0} жарнамамен ашылады: {1}/{0}");
    }
}
