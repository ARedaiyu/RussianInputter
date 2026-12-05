using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace RussianInputter
{
    public partial class MainWindow : Window
    {
        private readonly MainWindowViewModel _viewModel;

        /// <summary>
        /// 物理按键（WPF <see cref="Key"/>）到模拟键盘按键元素（<see cref="Border"/>）的映射，
        /// 便于按下 / 松开时按 Key 快速查找对应的按键元素。
        /// </summary>
        private readonly Dictionary<Key, Border> _keyElements = [];

        /// <summary>Shift 是否处于按下状态（用于识别“单独点按 Shift”）。</summary>
        private bool _shiftDown;

        /// <summary>本次 Shift 按下期间是否未按下其他键；为 true 时全部松开即切换语言。</summary>
        private bool _shiftSolo;

        /// <summary>最近一次按下的物理键，供 <see cref="OnPreviewTextInput"/> 判断是否需要抑制默认字符输入。</summary>
        private Key? _lastPressedKey;

        private static readonly Brush PressedBackground = new SolidColorBrush(Color.FromRgb(0x8F, 0xC1, 0xF7));
        private static readonly Brush PressedBorderBrush = new SolidColorBrush(Color.FromRgb(0x2F, 0x80, 0xED));

        // WASD 绿色系按下色（常规态由 WasdKeyStyle 提供）
        private static readonly Brush WasdPressedBackground = new SolidColorBrush(Color.FromRgb(0x7F, 0xD6, 0xA6));
        private static readonly Brush WasdPressedBorderBrush = new SolidColorBrush(Color.FromRgb(0x2E, 0x9E, 0x6B));

        // F / J 琥珀金色系按下色（常规态由 HomeKeyStyle 提供）
        private static readonly Brush HomePressedBackground = new SolidColorBrush(Color.FromRgb(0xF5, 0xCE, 0x7A));
        private static readonly Brush HomePressedBorderBrush = new SolidColorBrush(Color.FromRgb(0xD9, 0x9A, 0x2B));

        // 数字键紫色系按下色（常规态由 NumberKeyStyle 提供）
        private static readonly Brush NumberPressedBackground = new SolidColorBrush(Color.FromRgb(0xB7, 0x97, 0xEF));
        private static readonly Brush NumberPressedBorderBrush = new SolidColorBrush(Color.FromRgb(0x76, 0x49, 0xCC));

        // 其他字符键玫红色系按下色（常规态由 SymbolKeyStyle 提供）
        private static readonly Brush SymbolPressedBackground = new SolidColorBrush(Color.FromRgb(0xF0, 0x9B, 0xBD));
        private static readonly Brush SymbolPressedBorderBrush = new SolidColorBrush(Color.FromRgb(0xCC, 0x4E, 0x7E));

        /// <summary>WASD 常用移动键。</summary>
        private static readonly HashSet<Key> WasdKeys = [Key.W, Key.A, Key.S, Key.D];

        /// <summary>F / J 键盘定位键。</summary>
        private static readonly HashSet<Key> HomeKeys = [Key.F, Key.J];

        /// <summary>10 个数字键（D1 ~ D0）。</summary>
        private static readonly HashSet<Key> NumberKeys =
        [
            Key.D1, Key.D2, Key.D3, Key.D4, Key.D5,
            Key.D6, Key.D7, Key.D8, Key.D9, Key.D0
        ];

        /// <summary>11 个其他字符键（OEM 符号键）。</summary>
        private static readonly HashSet<Key> SymbolKeys =
        [
            Key.OemTilde, Key.OemMinus, Key.OemPlus,
            Key.OemOpenBrackets, Key.OemCloseBrackets, Key.OemPipe,
            Key.OemSemicolon, Key.OemQuotes,
            Key.OemComma, Key.OemPeriod, Key.OemQuestion
        ];

        public MainWindow()
        {
            InitializeComponent();
            FixWindow();

            _viewModel = DataContext as MainWindowViewModel;

            // 加载默认语言包，刷新窗口标题、语言下拉框与右列提示文本
            _viewModel.InitializeLanguages();

            RegisterKeyElements();

            // 构造末尾读取一次 CapsLock 状态，同步到 ViewModel 属性后刷新按键文本
            _viewModel.IsCapsLock = Keyboard.IsKeyToggled(Key.CapsLock);
            _viewModel.UpdateKeyTexts();
        }

        /// <summary>
        /// 按 XAML 中五行按键的物理顺序，把每个按键 Border 注册到 <see cref="_keyElements"/>。
        /// 数组顺序必须与 MainWindow.xaml 键盘布局逐行一致。
        /// </summary>
        private void RegisterKeyElements()
        {
            Key[][] layout =
            {
                // 第 1 行：ё 1 2 3 4 5 6 7 8 9 0 - = Backspace
                [
                    Key.OemTilde, Key.D1, Key.D2, Key.D3, Key.D4, Key.D5, Key.D6,
                    Key.D7, Key.D8, Key.D9, Key.D0, Key.OemMinus, Key.OemPlus, Key.Back
                ],
                // 第 2 行：Tab Й Ц У К Е Н Г Ш Щ З Х Ъ \
                [
                    Key.Tab, Key.Q, Key.W, Key.E, Key.R, Key.T, Key.Y, Key.U, Key.I, Key.O, Key.P,
                    Key.OemOpenBrackets, Key.OemCloseBrackets, Key.OemPipe
                ],
                // 第 3 行：Caps Ф Ы В А П Р О Л Д Ж Э Enter
                [
                    Key.CapsLock, Key.A, Key.S, Key.D, Key.F, Key.G, Key.H, Key.J, Key.K, Key.L,
                    Key.OemSemicolon, Key.OemQuotes, Key.Return
                ],
                // 第 4 行：Shift Я Ч С М И Т Ь Б Ю . Shift
                [
                    Key.LeftShift, Key.Z, Key.X, Key.C, Key.V, Key.B, Key.N, Key.M,
                    Key.OemComma, Key.OemPeriod, Key.OemQuestion, Key.RightShift
                ],
                // 第 5 行：Ctrl Win Alt Space Alt Win Menu Ctrl
                [
                    Key.LeftCtrl, Key.LWin, Key.LeftAlt, Key.Space,
                    Key.RightAlt, Key.RWin, Key.Apps, Key.RightCtrl
                ]
            };

            for (int row = 0; row < KeyboardPanel.Children.Count && row < layout.Length; row++)
            {
                if (KeyboardPanel.Children[row] is not StackPanel rowPanel)
                {
                    continue;
                }

                List<Border> borders = rowPanel.Children.OfType<Border>().ToList();
                for (int i = 0; i < borders.Count && i < layout[row].Length; i++)
                {
                    _keyElements[layout[row][i]] = borders[i];
                }
            }
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);
            Key key = ResolveKey(e);
            _lastPressedKey = key;
            SetKeyHighlight(key, true);
            HandleShiftTap(key, true);
            UpdateModifierState(key);
            _viewModel.UpdateKeyTexts();

            // 焦点在 InputBox 且按下的是 47 个编码键之一：按当前语言 / Shift / CapsLock 解析结果手动输入，
            // 并标记事件已处理，阻止 TextBox 的默认按键输入。
            // 若 Ctrl 已按下（如 Ctrl+A / Ctrl+C / Ctrl+V），跳过手动输入，保留系统默认组合键行为。
            if (ReferenceEquals(Keyboard.FocusedElement, InputBox) &&
                !IsCtrlPressed &&
                KeyboardLayoutMap.Mappings.ContainsKey(key))
            {
                string result = _viewModel.ResolveText(key);
                InsertIntoInputBox(result);
                e.Handled = true;
            }
        }

        protected override void OnPreviewKeyUp(KeyEventArgs e)
        {
            base.OnPreviewKeyUp(e);
            Key key = ResolveKey(e);
            SetKeyHighlight(key, false);
            HandleShiftTap(key, false);
            UpdateModifierState(key);
            _viewModel.UpdateKeyTexts();
        }

        protected override void OnPreviewTextInput(TextCompositionEventArgs e)
        {
            base.OnPreviewTextInput(e);

            // 47 个编码键已在 PreviewKeyDown 中手动写入 InputBox，这里兜底阻止 TextBox 默认字符输入；
            // 其余可产生文本的键（如空格）保持默认行为。Ctrl 组合键（Ctrl+A/C/V 等）不拦截。
            if (ReferenceEquals(Keyboard.FocusedElement, InputBox) &&
                !IsCtrlPressed &&
                _lastPressedKey is Key lastKey &&
                KeyboardLayoutMap.Mappings.ContainsKey(lastKey))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// 把解析出的字符写入 InputBox：先删除当前选中的文本，再在原选区起点
        /// （无选区时即光标处）插入结果，并把光标移到插入文本之后。
        /// </summary>
        private void InsertIntoInputBox(string text)
        {
            int start = InputBox.SelectionStart;
            int length = InputBox.SelectionLength;

            string updated = InputBox.Text.Remove(start, length).Insert(start, text);
            InputBox.Text = updated;

            InputBox.CaretIndex = start + text.Length;
            InputBox.SelectionLength = 0;
        }

        /// <summary>Alt 等系统键在 <see cref="KeyEventArgs.Key"/> 中为 <see cref="Key.System"/>，需取 <see cref="KeyEventArgs.SystemKey"/>。</summary>
        private static Key ResolveKey(KeyEventArgs e)
        {
            return e.Key == Key.System ? e.SystemKey : e.Key;
        }

        /// <summary>当前左右 Ctrl 是否有任一按下；用于在 Ctrl 组合键时跳过自定义文本输入。</summary>
        private static bool IsCtrlPressed =>
            (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;

        /// <summary>
        /// 按下 / 松开 CapsLock、Shift 时同步 ViewModel 状态：
        /// CapsLock 读取系统开关状态；Shift 按左右任一键是否按下判断，兼容双键同时按下。
        /// </summary>
        private void UpdateModifierState(Key key)
        {
            if (key == Key.CapsLock)
            {
                _viewModel.IsCapsLock = Keyboard.IsKeyToggled(Key.CapsLock);
            }
            else if (key == Key.LeftShift || key == Key.RightShift)
            {
                _viewModel.IsShift = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
            }
        }

        /// <summary>
        /// 识别“单独点按 Shift”：Shift 按下期间没有按下任何其他键，
        /// 当左右 Shift 全部松开时切换一次英语 / 俄语（俄语→英语→俄语……）。
        /// 若 Shift 按住期间按下过其他键（如组合快捷键），则本次不切换。
        /// </summary>
        private void HandleShiftTap(Key key, bool pressed)
        {
            bool isShift = key == Key.LeftShift || key == Key.RightShift;

            if (pressed)
            {
                if (isShift)
                {
                    // 首个 Shift 按下时开始一次新手势；重复按下（长按自动重复）不重置标记
                    if (!_shiftDown)
                    {
                        _shiftDown = true;
                        _shiftSolo = true;
                    }
                }
                else if (_shiftDown)
                {
                    // Shift 按住期间按下了其他键，本次不算单独点按
                    _shiftSolo = false;
                }
            }
            else if (isShift)
            {
                bool stillDown = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
                if (!stillDown)
                {
                    // 左右 Shift 均已松开，手势结束
                    if (_shiftSolo)
                    {
                        _viewModel.IsEnglish = !_viewModel.IsEnglish;
                    }

                    _shiftDown = false;
                    _shiftSolo = false;
                }
            }
        }

        /// <summary>按下时高亮对应按键，松开时清除本地覆盖值以恢复样式。</summary>
        private void SetKeyHighlight(Key key, bool pressed)
        {
            if (!_keyElements.TryGetValue(key, out Border border))
            {
                return;
            }

            if (pressed)
            {
                // 按按键分组使用对应的按下色；松开时 ClearValue 恢复样式中的常规色
                if (WasdKeys.Contains(key))
                {
                    border.Background = WasdPressedBackground;
                    border.BorderBrush = WasdPressedBorderBrush;
                }
                else if (HomeKeys.Contains(key))
                {
                    border.Background = HomePressedBackground;
                    border.BorderBrush = HomePressedBorderBrush;
                }
                else if (NumberKeys.Contains(key))
                {
                    border.Background = NumberPressedBackground;
                    border.BorderBrush = NumberPressedBorderBrush;
                }
                else if (SymbolKeys.Contains(key))
                {
                    border.Background = SymbolPressedBackground;
                    border.BorderBrush = SymbolPressedBorderBrush;
                }
                else
                {
                    border.Background = PressedBackground;
                    border.BorderBrush = PressedBorderBrush;
                }
            }
            else
            {
                border.ClearValue(BackgroundProperty);
                border.ClearValue(BorderBrushProperty);
            }
        }

        private void FixWindow()
        {
            WindowStyle = WindowStyle.SingleBorderWindow;

            Width += 16;
            Height += 39;

            MinWidth = Width;
            MinHeight = Height;
        }
    }
}
