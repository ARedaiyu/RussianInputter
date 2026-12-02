using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace RussianInputter
{
    /// <summary>
    /// MainWindow 的视图模型：暴露主键盘 47 个编码键的显示文本。
    /// 以下字段经 <see cref="ObservablePropertyAttribute"/> 源生成器生成同名公共属性
    /// （如 keyQ -> KeyQ、keyD1 -> KeyD1、keyOemTilde -> KeyOemTilde），并实现属性变更通知。
    /// 文本初始为空，由 <see cref="UpdateKeyTexts"/> 按语言与 Shift 状态统一赋值。
    /// </summary>
    public partial class MainWindowViewModel : ObservableObject
    {
        /// <summary>是否为英语布局：true = 英语（US）；false = 俄语（ЙЦУКЕН，默认）。</summary>
        [ObservableProperty] private bool isEnglish;

        /// <summary>是否按下 Shift：true = 取上档字符；false = 取下档字符。</summary>
        [ObservableProperty] private bool isShift;

        /// <summary>大写锁定是否开启：true = CapsLock 开启；false = 关闭。</summary>
        [ObservableProperty] private bool isCapsLock;

        // ===== 界面语言（下拉框 + 窗口标题 + 右列提示文本） =====

        /// <summary>默认界面语言代码（语言两字码-国家/地区两字码）。</summary>
        private const string DefaultLanguageCode = "zh-CN";

        /// <summary>下拉框语言代码的固定顺序（语言两字码-国家/地区两字码）。</summary>
        private static readonly string[] SupportedLanguageCodes =
        [
            "en-US", "zh-CN", "ru-RU",
            "ja-JP", "ko-KR", "fr-FR", "de-DE", "es-ES", "it-IT",
            "pt-BR", "ar-SA", "hi-IN", "th-TH", "vi-VN", "tr-TR", "pl-PL"
        ];

        /// <summary>窗口标题，初始为空，由 <see cref="InitializeLanguages"/> 从语言包加载。</summary>
        [ObservableProperty] private string windowTitle = string.Empty;

        /// <summary>右列操作提示文本（多行合并为单个字符串，内含换行），初始为空，由语言包加载。</summary>
        [ObservableProperty] private string helpText = string.Empty;

        /// <summary>当前选中的界面语言代码（如 zh-CN）。</summary>
        [ObservableProperty] private string selectedLanguageCode = DefaultLanguageCode;

        /// <summary>下拉框可选语言列表；显示名随当前语言本地化。</summary>
        public ObservableCollection<LanguageOption> Languages { get; } = [];

        /// <summary>各语言在其自身语言中的名称缓存（语言代码 -> 原生名称，如 zh-CN -> 中文（中国））。</summary>
        private readonly Dictionary<string, string> _nativeLanguageNames = [];

        public MainWindowViewModel()
        {
            // 构造时先填充代码项，保证 XAML 绑定在设计期/运行期都能选中默认项；
            // 显示名与具体文案由 InitializeLanguages() 从语言包加载。
            foreach (string code in SupportedLanguageCodes)
            {
                Languages.Add(new LanguageOption { Code = code, DisplayName = code });
            }
        }

        /// <summary>窗口初始化完成后调用：加载默认语言包并刷新全部界面文案。</summary>
        public void InitializeLanguages()
        {
            ApplyLanguage(SelectedLanguageCode);
        }

        /// <summary>下拉框选择变化时切换语言包。</summary>
        partial void OnSelectedLanguageCodeChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                ApplyLanguage(value);
            }
        }

        /// <summary>加载指定语言包，更新窗口标题、提示文本与下拉框全部选项的显示名。</summary>
        private void ApplyLanguage(string languageCode)
        {
            LanguagePack pack = LanguagePackLoader.Load(languageCode);

            WindowTitle = pack.WindowTitle;
            HelpText = pack.HelpText;

            foreach (LanguageOption option in Languages)
            {
                // 前半部分：该语言在当前界面语言中的名称；后半部分：该语言在其自身语言中的名称
                string localizedName = pack.Languages.TryGetValue(option.Code, out string displayName)
                    ? displayName
                    : option.Code;
                string nativeName = GetNativeLanguageName(option.Code);
                option.DisplayName = $"{localizedName} / {nativeName}";
            }
        }

        /// <summary>获取指定语言在其自身语言中的名称（如 zh-CN → 中文（中国）），结果缓存避免重复读取资源。</summary>
        private string GetNativeLanguageName(string languageCode)
        {
            if (!_nativeLanguageNames.TryGetValue(languageCode, out string nativeName))
            {
                nativeName = LanguagePackLoader.Load(languageCode).LanguageName;
                _nativeLanguageNames[languageCode] = nativeName;
            }

            return nativeName;
        }

        // ===== 第 1 行：数字行（ё 1 2 3 4 5 6 7 8 9 0 - =） =====
        [ObservableProperty] private string keyOemTilde;
        [ObservableProperty] private string keyD1;
        [ObservableProperty] private string keyD2;
        [ObservableProperty] private string keyD3;
        [ObservableProperty] private string keyD4;
        [ObservableProperty] private string keyD5;
        [ObservableProperty] private string keyD6;
        [ObservableProperty] private string keyD7;
        [ObservableProperty] private string keyD8;
        [ObservableProperty] private string keyD9;
        [ObservableProperty] private string keyD0;
        [ObservableProperty] private string keyOemMinus;
        [ObservableProperty] private string keyOemPlus;

        // ===== 第 2 行：Й Ц У К Е Н Г Ш Щ З Х Ъ \ =====
        [ObservableProperty] private string keyQ;
        [ObservableProperty] private string keyW;
        [ObservableProperty] private string keyE;
        [ObservableProperty] private string keyR;
        [ObservableProperty] private string keyT;
        [ObservableProperty] private string keyY;
        [ObservableProperty] private string keyU;
        [ObservableProperty] private string keyI;
        [ObservableProperty] private string keyO;
        [ObservableProperty] private string keyP;
        [ObservableProperty] private string keyOemOpenBrackets;
        [ObservableProperty] private string keyOemCloseBrackets;
        [ObservableProperty] private string keyOemPipe;

        // ===== 第 3 行：Ф Ы В А П Р О Л Д Ж Э =====
        [ObservableProperty] private string keyA;
        [ObservableProperty] private string keyS;
        [ObservableProperty] private string keyD;
        [ObservableProperty] private string keyF;
        [ObservableProperty] private string keyG;
        [ObservableProperty] private string keyH;
        [ObservableProperty] private string keyJ;
        [ObservableProperty] private string keyK;
        [ObservableProperty] private string keyL;
        [ObservableProperty] private string keyOemSemicolon;
        [ObservableProperty] private string keyOemQuotes;

        // ===== 第 4 行：Я Ч С М И Т Ь Б Ю . =====
        [ObservableProperty] private string keyZ;
        [ObservableProperty] private string keyX;
        [ObservableProperty] private string keyC;
        [ObservableProperty] private string keyV;
        [ObservableProperty] private string keyB;
        [ObservableProperty] private string keyN;
        [ObservableProperty] private string keyM;
        [ObservableProperty] private string keyOemComma;
        [ObservableProperty] private string keyOemPeriod;
        [ObservableProperty] private string keyOemQuestion;

        /// <summary>
        /// 根据当前 <see cref="IsEnglish"/>、<see cref="IsShift"/> 与 <see cref="IsCapsLock"/> 状态，
        /// 为 47 个编码键的公共文本属性赋值。
        /// </summary>
        public void UpdateKeyTexts()
        {
            // 第 1 行：数字行
            KeyOemTilde = ResolveText(Key.OemTilde);
            KeyD1 = ResolveText(Key.D1);
            KeyD2 = ResolveText(Key.D2);
            KeyD3 = ResolveText(Key.D3);
            KeyD4 = ResolveText(Key.D4);
            KeyD5 = ResolveText(Key.D5);
            KeyD6 = ResolveText(Key.D6);
            KeyD7 = ResolveText(Key.D7);
            KeyD8 = ResolveText(Key.D8);
            KeyD9 = ResolveText(Key.D9);
            KeyD0 = ResolveText(Key.D0);
            KeyOemMinus = ResolveText(Key.OemMinus);
            KeyOemPlus = ResolveText(Key.OemPlus);

            // 第 2 行
            KeyQ = ResolveText(Key.Q);
            KeyW = ResolveText(Key.W);
            KeyE = ResolveText(Key.E);
            KeyR = ResolveText(Key.R);
            KeyT = ResolveText(Key.T);
            KeyY = ResolveText(Key.Y);
            KeyU = ResolveText(Key.U);
            KeyI = ResolveText(Key.I);
            KeyO = ResolveText(Key.O);
            KeyP = ResolveText(Key.P);
            KeyOemOpenBrackets = ResolveText(Key.OemOpenBrackets);
            KeyOemCloseBrackets = ResolveText(Key.OemCloseBrackets);
            KeyOemPipe = ResolveText(Key.OemPipe);

            // 第 3 行
            KeyA = ResolveText(Key.A);
            KeyS = ResolveText(Key.S);
            KeyD = ResolveText(Key.D);
            KeyF = ResolveText(Key.F);
            KeyG = ResolveText(Key.G);
            KeyH = ResolveText(Key.H);
            KeyJ = ResolveText(Key.J);
            KeyK = ResolveText(Key.K);
            KeyL = ResolveText(Key.L);
            KeyOemSemicolon = ResolveText(Key.OemSemicolon);
            KeyOemQuotes = ResolveText(Key.OemQuotes);

            // 第 4 行
            KeyZ = ResolveText(Key.Z);
            KeyX = ResolveText(Key.X);
            KeyC = ResolveText(Key.C);
            KeyV = ResolveText(Key.V);
            KeyB = ResolveText(Key.B);
            KeyN = ResolveText(Key.N);
            KeyM = ResolveText(Key.M);
            KeyOemComma = ResolveText(Key.OemComma);
            KeyOemPeriod = ResolveText(Key.OemPeriod);
            KeyOemQuestion = ResolveText(Key.OemQuestion);
        }

        /// <summary>
        /// 按当前 <see cref="IsEnglish"/>、<see cref="IsShift"/> 与 <see cref="IsCapsLock"/> 状态，
        /// 从 <see cref="KeyboardLayoutMap"/> 中解析单个按键的文本。
        /// 既用于刷新键盘按键显示，也用于 InputBox 的实际输入。
        /// </summary>
        public string ResolveText(Key key)
        {
            KeyMapping mapping = KeyboardLayoutMap.Mappings[key];

            // 大写锁定只影响当前语言下需要切换大小写的键（英语 26 个字母；俄语字母及 ё/х/ъ/ж/э/б/ю）
            bool capsToggle = IsEnglish ? mapping.EnglishCapsLockToggle : mapping.RussianCapsLockToggle;

            // 最终是否取上档（大写）文本：
            //  - 不受 CapsLock 影响的键：仅由 Shift 决定（数字、标点等）；
            //  - 受影响的键：CapsLock 开启时反转 Shift 效果——Caps 单独按取大写，Caps+Shift 取小写。
            bool useShiftText = IsShift;
            if (capsToggle && IsCapsLock)
            {
                useShiftText = !IsShift;
            }

            if (IsEnglish)
            {
                return useShiftText ? mapping.EnglishWithShift : mapping.EnglishNoShift;
            }

            return useShiftText ? mapping.RussianWithShift : mapping.RussianNoShift;
        }
    }

    /// <summary>
    /// 语言下拉框选项：<see cref="Code"/> 为后台值（语言两字码-国家/地区两字码，如 en-US），
    /// <see cref="DisplayName"/> 为当前语言下的前台显示名称。
    /// </summary>
    public partial class LanguageOption : ObservableObject
    {
        [ObservableProperty] private string code = string.Empty;

        [ObservableProperty] private string displayName = string.Empty;
    }
}
