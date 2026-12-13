using System;
using System.Collections.Generic;
using UnityEngine;

public enum Language
{
    English,
    Ukrainian
}

// The English text is the key: English returns it as is, other languages look it up in their table.
public static class Localization
{
    private const string LanguageKey = "Language";

    private static readonly Dictionary<string, string> UkrainianTable = new Dictionary<string, string>
    {
        // Menus
        ["PLAY"] = "ГРАТИ",
        ["SETTINGS"] = "НАЛАШТУВАННЯ",
        ["QUIT"] = "ВИХІД",
        ["BACK"] = "НАЗАД",
        ["PAUSED"] = "ПАУЗА",
        ["RESUME"] = "ПРОДОВЖИТИ",
        ["MAIN MENU"] = "ГОЛОВНЕ МЕНЮ",
        ["RESTART"] = "ЗАНОВО",
        ["NEXT"] = "ДАЛІ",
        ["YOU DIED"] = "ВИ ЗАГИНУЛИ",
        ["LEVEL COMPLETE"] = "РІВЕНЬ ПРОЙДЕНО",
        ["THE WARDEN"] = "НАГЛЯДАЧ",

        // Controls
        ["CONTROLS"] = "КЕРУВАННЯ",
        ["KEYBOARD & MOUSE"] = "КЛАВІАТУРА І МИША",
        ["GAMEPAD"] = "ГЕЙМПАД",
        ["RESET TO DEFAULT"] = "СКИНУТИ ДО СТАНДАРТНИХ",
        ["Press a key..."] = "Натисніть клавішу...",
        ["Press a button..."] = "Натисніть кнопку...",
        ["Move"] = "Рух",
        ["Move Up"] = "Вперед",
        ["Move Down"] = "Назад",
        ["Move Left"] = "Вліво",
        ["Move Right"] = "Вправо",
        ["Look"] = "Огляд",
        ["Jump"] = "Стрибок",
        ["Sprint"] = "Біг",
        ["Fire"] = "Вогонь",
        ["Alternate fire"] = "Альт. вогонь",
        ["Reload"] = "Перезарядка",
        ["Interact"] = "Взаємодія",
        ["Kick"] = "Удар",
        ["Next weapon"] = "Наступна зброя",
        ["Previous weapon"] = "Попередня зброя",
        ["Revolver"] = "Револьвер",
        ["Shotgun"] = "Дробовик",
        ["SMG"] = "Пістолет-кулемет",
        ["Grenade"] = "Граната",
        ["Mouse"] = "Миша",
        ["Left Stick"] = "Лівий стік",
        ["Right Stick"] = "Правий стік",

        // Settings
        ["RESOLUTION"] = "ЕКРАН",
        ["FULLSCREEN"] = "ПОВНИЙ ЕКРАН",
        ["ON"] = "ТАК",
        ["OFF"] = "НІ",
        ["FPS LIMIT"] = "ЛІМІТ FPS",
        ["BLOOD"] = "КРОВ",
        ["INVERT Y"] = "ІНВЕРСІЯ Y",
        ["LANGUAGE"] = "МОВА",
        ["VOLUME"] = "ГУЧНІСТЬ",
        ["SENSITIVITY"] = "ЧУТЛИВІСТЬ",

        // HUD
        ["Armor"] = "Броня",
        ["Kills"] = "Вбито",
        ["Time"] = "Час",
        ["Key cards"] = "Ключ-картки",
        ["Red"] = "Червона",
        ["Blue"] = "Синя",
        ["Yellow"] = "Жовта",

        // Tutorial
        ["Aim"] = "Приціл",
        ["Weapons"] = "Зброя",
        ["{0} to strike"] = "{0} вдарити",

        // Story screens
        ["Skip"] = "Пропустити",

        // Interaction prompts
        ["Open door"] = "Відчинити двері",
        ["Close door"] = "Зачинити двері",
        ["Pick up Grenade"] = "Підібрати гранату",
        ["Pick up Revolver"] = "Підібрати револьвер",
        ["Pick up Shotgun"] = "Підібрати дробовик",
        ["Pick up SMG"] = "Підібрати автомат",

        // Intro
        ["You wake up on the cold floor of a small room. Your head hurts, and you don't remember how you got here."] =
            "Ви приходите до тями на холодній підлозі невеликої кімнати. Голова болить, і ви не пам'ятаєте, як сюди потрапили.",
        ["A red light flashes above the door. A voice from the speaker repeats: \"Warning. Facility lockdown. All exits are sealed.\""] =
            "Над дверима блимає червоне світло. Голос із динаміка повторює: «Увага. Об'єкт заблоковано. Усі виходи закрито.»",
        ["Something has gone wrong. The guards are attacking anyone they see, and no help is coming."] =
            "Щось пішло не так. Охоронці нападають на всіх, кого бачать, а допомоги чекати нізвідки.",
        ["You find a pistol and an old note: \"The main gate is guarded by the Warden. If you want to get out, you'll have to defeat him.\""] =
            "Ви знаходите пістолет і стару записку: «Головні ворота охороняє Наглядач. Якщо хочете вибратися, вам доведеться його здолати.»",
        ["Fight your way through the facility. Defeat the Warden. Get out alive."] =
            "Пробийтеся крізь об'єкт. Переможіть Наглядача. Виберіться живими.",

        // Outro
        ["The Warden is dead."] = "Наглядач мертвий.",
        ["The alarms are still screaming, but the facility has gone strangely quiet. The guards are gone. No one is coming for you."] =
            "Сирени все ще виють, але на об'єкті запала дивна тиша. Охоронців більше немає. Ніхто не прийде по вас.",
        ["You make your way through the facility. The main gate is just ahead."] =
            "Ви йдете крізь об'єкт. Головні ворота вже зовсім близько.",
        ["For the first time since you woke up, the way out is finally clear."] =
            "Вперше відтоді, як ви отямилися, шлях на волю вільний.",
        ["You step outside and leave the facility behind."] =
            "Ви виходите назовні й залишаєте об'єкт позаду.",
        ["You survived."] = "Ви вижили.",
        ["Whatever happened here, the nightmare is over."] = "Що б тут не сталося, кошмар скінчився.",
        ["For now."] = "Поки що."
    };

    private static Language _current = (Language)PlayerPrefs.GetInt(LanguageKey, (int)Language.English);

    public static event Action Changed;

    public static Language Current
    {
        get => _current;
        set
        {
            if (value == _current)
            {
                return;
            }

            _current = value;
            PlayerPrefs.SetInt(LanguageKey, (int)value);
            Changed?.Invoke();
        }
    }

    public static string Get(string text)
    {
        if (_current == Language.Ukrainian && UkrainianTable.TryGetValue(text, out string translation))
        {
            return translation;
        }

        return text;
    }

    // Each language is shown in its own language.
    public static string GetName(Language language)
    {
        return language == Language.Ukrainian ? "УКРАЇНСЬКА" : "ENGLISH";
    }
}
