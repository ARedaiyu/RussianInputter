namespace RussianInputter
{
    /// <summary>
    /// 单个编码键在英语（US）与俄语（ЙЦУКЕН）布局下的映射信息。
    /// </summary>
    public class KeyMapping
    {
        /// <summary>英语布局、未按下 Shift 时输出的文本。</summary>
        public string EnglishNoShift { get; set; }

        /// <summary>英语布局、按下 Shift 时输出的文本。</summary>
        public string EnglishWithShift { get; set; }

        /// <summary>英语布局下，按下大写锁定（CapsLock）时该键是否需要切换大小写。</summary>
        public bool EnglishCapsLockToggle { get; set; }

        /// <summary>俄语布局、未按下 Shift 时输出的文本。</summary>
        public string RussianNoShift { get; set; }

        /// <summary>俄语布局、按下 Shift 时输出的文本。</summary>
        public string RussianWithShift { get; set; }

        /// <summary>俄语布局下，按下大写锁定（CapsLock）时该键是否需要切换大小写。</summary>
        public bool RussianCapsLockToggle { get; set; }
    }
}
