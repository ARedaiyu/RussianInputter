using System.Collections.Generic;
using System.Windows.Input;

namespace RussianInputter
{
    /// <summary>
    /// 主键盘 47 个编码键（10 个数字、26 个字母、11 个其他字符键）的布局映射表。
    /// 键为 WPF 的 <see cref="Key"/> 枚举，值为该键在英语 / 俄语布局下的映射信息。
    /// </summary>
    public static class KeyboardLayoutMap
    {
        public static readonly Dictionary<Key, KeyMapping> Mappings = new()
        {
            // ===== 第 1 行：数字行（ё 1 2 3 4 5 6 7 8 9 0 - =） =====
            [Key.OemTilde] = new KeyMapping
            {
                EnglishNoShift = "`", EnglishWithShift = "~", EnglishCapsLockToggle = false,
                RussianNoShift = "ё", RussianWithShift = "Ё", RussianCapsLockToggle = true
            },
            [Key.D1] = new KeyMapping
            {
                EnglishNoShift = "1", EnglishWithShift = "!", EnglishCapsLockToggle = false,
                RussianNoShift = "1", RussianWithShift = "!", RussianCapsLockToggle = false
            },
            [Key.D2] = new KeyMapping
            {
                EnglishNoShift = "2", EnglishWithShift = "@", EnglishCapsLockToggle = false,
                RussianNoShift = "2", RussianWithShift = "\"", RussianCapsLockToggle = false
            },
            [Key.D3] = new KeyMapping
            {
                EnglishNoShift = "3", EnglishWithShift = "#", EnglishCapsLockToggle = false,
                RussianNoShift = "3", RussianWithShift = "№", RussianCapsLockToggle = false
            },
            [Key.D4] = new KeyMapping
            {
                EnglishNoShift = "4", EnglishWithShift = "$", EnglishCapsLockToggle = false,
                RussianNoShift = "4", RussianWithShift = ";", RussianCapsLockToggle = false
            },
            [Key.D5] = new KeyMapping
            {
                EnglishNoShift = "5", EnglishWithShift = "%", EnglishCapsLockToggle = false,
                RussianNoShift = "5", RussianWithShift = "%", RussianCapsLockToggle = false
            },
            [Key.D6] = new KeyMapping
            {
                EnglishNoShift = "6", EnglishWithShift = "^", EnglishCapsLockToggle = false,
                RussianNoShift = "6", RussianWithShift = ":", RussianCapsLockToggle = false
            },
            [Key.D7] = new KeyMapping
            {
                EnglishNoShift = "7", EnglishWithShift = "&", EnglishCapsLockToggle = false,
                RussianNoShift = "7", RussianWithShift = "?", RussianCapsLockToggle = false
            },
            [Key.D8] = new KeyMapping
            {
                EnglishNoShift = "8", EnglishWithShift = "*", EnglishCapsLockToggle = false,
                RussianNoShift = "8", RussianWithShift = "*", RussianCapsLockToggle = false
            },
            [Key.D9] = new KeyMapping
            {
                EnglishNoShift = "9", EnglishWithShift = "(", EnglishCapsLockToggle = false,
                RussianNoShift = "9", RussianWithShift = "(", RussianCapsLockToggle = false
            },
            [Key.D0] = new KeyMapping
            {
                EnglishNoShift = "0", EnglishWithShift = ")", EnglishCapsLockToggle = false,
                RussianNoShift = "0", RussianWithShift = ")", RussianCapsLockToggle = false
            },
            [Key.OemMinus] = new KeyMapping
            {
                EnglishNoShift = "-", EnglishWithShift = "_", EnglishCapsLockToggle = false,
                RussianNoShift = "-", RussianWithShift = "_", RussianCapsLockToggle = false
            },
            [Key.OemPlus] = new KeyMapping
            {
                EnglishNoShift = "=", EnglishWithShift = "+", EnglishCapsLockToggle = false,
                RussianNoShift = "=", RussianWithShift = "+", RussianCapsLockToggle = false
            },

            // ===== 第 2 行：Й Ц У К Е Н Г Ш Щ З Х Ъ \ =====
            [Key.Q] = new KeyMapping
            {
                EnglishNoShift = "q", EnglishWithShift = "Q", EnglishCapsLockToggle = true,
                RussianNoShift = "й", RussianWithShift = "Й", RussianCapsLockToggle = true
            },
            [Key.W] = new KeyMapping
            {
                EnglishNoShift = "w", EnglishWithShift = "W", EnglishCapsLockToggle = true,
                RussianNoShift = "ц", RussianWithShift = "Ц", RussianCapsLockToggle = true
            },
            [Key.E] = new KeyMapping
            {
                EnglishNoShift = "e", EnglishWithShift = "E", EnglishCapsLockToggle = true,
                RussianNoShift = "у", RussianWithShift = "У", RussianCapsLockToggle = true
            },
            [Key.R] = new KeyMapping
            {
                EnglishNoShift = "r", EnglishWithShift = "R", EnglishCapsLockToggle = true,
                RussianNoShift = "к", RussianWithShift = "К", RussianCapsLockToggle = true
            },
            [Key.T] = new KeyMapping
            {
                EnglishNoShift = "t", EnglishWithShift = "T", EnglishCapsLockToggle = true,
                RussianNoShift = "е", RussianWithShift = "Е", RussianCapsLockToggle = true
            },
            [Key.Y] = new KeyMapping
            {
                EnglishNoShift = "y", EnglishWithShift = "Y", EnglishCapsLockToggle = true,
                RussianNoShift = "н", RussianWithShift = "Н", RussianCapsLockToggle = true
            },
            [Key.U] = new KeyMapping
            {
                EnglishNoShift = "u", EnglishWithShift = "U", EnglishCapsLockToggle = true,
                RussianNoShift = "г", RussianWithShift = "Г", RussianCapsLockToggle = true
            },
            [Key.I] = new KeyMapping
            {
                EnglishNoShift = "i", EnglishWithShift = "I", EnglishCapsLockToggle = true,
                RussianNoShift = "ш", RussianWithShift = "Ш", RussianCapsLockToggle = true
            },
            [Key.O] = new KeyMapping
            {
                EnglishNoShift = "o", EnglishWithShift = "O", EnglishCapsLockToggle = true,
                RussianNoShift = "щ", RussianWithShift = "Щ", RussianCapsLockToggle = true
            },
            [Key.P] = new KeyMapping
            {
                EnglishNoShift = "p", EnglishWithShift = "P", EnglishCapsLockToggle = true,
                RussianNoShift = "з", RussianWithShift = "З", RussianCapsLockToggle = true
            },
            [Key.OemOpenBrackets] = new KeyMapping
            {
                EnglishNoShift = "[", EnglishWithShift = "{", EnglishCapsLockToggle = false,
                RussianNoShift = "х", RussianWithShift = "Х", RussianCapsLockToggle = true
            },
            [Key.OemCloseBrackets] = new KeyMapping
            {
                EnglishNoShift = "]", EnglishWithShift = "}", EnglishCapsLockToggle = false,
                RussianNoShift = "ъ", RussianWithShift = "Ъ", RussianCapsLockToggle = true
            },
            [Key.OemPipe] = new KeyMapping
            {
                EnglishNoShift = "\\", EnglishWithShift = "|", EnglishCapsLockToggle = false,
                RussianNoShift = "\\", RussianWithShift = "/", RussianCapsLockToggle = false
            },

            // ===== 第 3 行：Ф Ы В А П Р О Л Д Ж Э =====
            [Key.A] = new KeyMapping
            {
                EnglishNoShift = "a", EnglishWithShift = "A", EnglishCapsLockToggle = true,
                RussianNoShift = "ф", RussianWithShift = "Ф", RussianCapsLockToggle = true
            },
            [Key.S] = new KeyMapping
            {
                EnglishNoShift = "s", EnglishWithShift = "S", EnglishCapsLockToggle = true,
                RussianNoShift = "ы", RussianWithShift = "Ы", RussianCapsLockToggle = true
            },
            [Key.D] = new KeyMapping
            {
                EnglishNoShift = "d", EnglishWithShift = "D", EnglishCapsLockToggle = true,
                RussianNoShift = "в", RussianWithShift = "В", RussianCapsLockToggle = true
            },
            [Key.F] = new KeyMapping
            {
                EnglishNoShift = "f", EnglishWithShift = "F", EnglishCapsLockToggle = true,
                RussianNoShift = "а", RussianWithShift = "А", RussianCapsLockToggle = true
            },
            [Key.G] = new KeyMapping
            {
                EnglishNoShift = "g", EnglishWithShift = "G", EnglishCapsLockToggle = true,
                RussianNoShift = "п", RussianWithShift = "П", RussianCapsLockToggle = true
            },
            [Key.H] = new KeyMapping
            {
                EnglishNoShift = "h", EnglishWithShift = "H", EnglishCapsLockToggle = true,
                RussianNoShift = "р", RussianWithShift = "Р", RussianCapsLockToggle = true
            },
            [Key.J] = new KeyMapping
            {
                EnglishNoShift = "j", EnglishWithShift = "J", EnglishCapsLockToggle = true,
                RussianNoShift = "о", RussianWithShift = "О", RussianCapsLockToggle = true
            },
            [Key.K] = new KeyMapping
            {
                EnglishNoShift = "k", EnglishWithShift = "K", EnglishCapsLockToggle = true,
                RussianNoShift = "л", RussianWithShift = "Л", RussianCapsLockToggle = true
            },
            [Key.L] = new KeyMapping
            {
                EnglishNoShift = "l", EnglishWithShift = "L", EnglishCapsLockToggle = true,
                RussianNoShift = "д", RussianWithShift = "Д", RussianCapsLockToggle = true
            },
            [Key.OemSemicolon] = new KeyMapping
            {
                EnglishNoShift = ";", EnglishWithShift = ":", EnglishCapsLockToggle = false,
                RussianNoShift = "ж", RussianWithShift = "Ж", RussianCapsLockToggle = true
            },
            [Key.OemQuotes] = new KeyMapping
            {
                EnglishNoShift = "'", EnglishWithShift = "\"", EnglishCapsLockToggle = false,
                RussianNoShift = "э", RussianWithShift = "Э", RussianCapsLockToggle = true
            },

            // ===== 第 4 行：Я Ч С М И Т Ь Б Ю . =====
            [Key.Z] = new KeyMapping
            {
                EnglishNoShift = "z", EnglishWithShift = "Z", EnglishCapsLockToggle = true,
                RussianNoShift = "я", RussianWithShift = "Я", RussianCapsLockToggle = true
            },
            [Key.X] = new KeyMapping
            {
                EnglishNoShift = "x", EnglishWithShift = "X", EnglishCapsLockToggle = true,
                RussianNoShift = "ч", RussianWithShift = "Ч", RussianCapsLockToggle = true
            },
            [Key.C] = new KeyMapping
            {
                EnglishNoShift = "c", EnglishWithShift = "C", EnglishCapsLockToggle = true,
                RussianNoShift = "с", RussianWithShift = "С", RussianCapsLockToggle = true
            },
            [Key.V] = new KeyMapping
            {
                EnglishNoShift = "v", EnglishWithShift = "V", EnglishCapsLockToggle = true,
                RussianNoShift = "м", RussianWithShift = "М", RussianCapsLockToggle = true
            },
            [Key.B] = new KeyMapping
            {
                EnglishNoShift = "b", EnglishWithShift = "B", EnglishCapsLockToggle = true,
                RussianNoShift = "и", RussianWithShift = "И", RussianCapsLockToggle = true
            },
            [Key.N] = new KeyMapping
            {
                EnglishNoShift = "n", EnglishWithShift = "N", EnglishCapsLockToggle = true,
                RussianNoShift = "т", RussianWithShift = "Т", RussianCapsLockToggle = true
            },
            [Key.M] = new KeyMapping
            {
                EnglishNoShift = "m", EnglishWithShift = "M", EnglishCapsLockToggle = true,
                RussianNoShift = "ь", RussianWithShift = "Ь", RussianCapsLockToggle = true
            },
            [Key.OemComma] = new KeyMapping
            {
                EnglishNoShift = ",", EnglishWithShift = "<", EnglishCapsLockToggle = false,
                RussianNoShift = "б", RussianWithShift = "Б", RussianCapsLockToggle = true
            },
            [Key.OemPeriod] = new KeyMapping
            {
                EnglishNoShift = ".", EnglishWithShift = ">", EnglishCapsLockToggle = false,
                RussianNoShift = "ю", RussianWithShift = "Ю", RussianCapsLockToggle = true
            },
            [Key.OemQuestion] = new KeyMapping
            {
                EnglishNoShift = "/", EnglishWithShift = "?", EnglishCapsLockToggle = false,
                RussianNoShift = ".", RussianWithShift = ",", RussianCapsLockToggle = false
            }
        };
    }
}
