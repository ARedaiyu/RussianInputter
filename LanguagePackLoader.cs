using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Resources;

namespace RussianInputter
{
    /// <summary>
    /// 语言包加载器：从程序集 WPF 资源（Build Action = Resource）中读取
    /// Resources/Languages/{语言代码}.json 并反序列化为 <see cref="LanguagePack"/>。
    /// </summary>
    public static class LanguagePackLoader
    {
        private const string ResourceUriFormat = "pack://application:,,,/Resources/Languages/{0}.json";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        /// <summary>按语言代码（如 zh-CN）加载对应语言包；资源缺失或解析失败时抛出异常。</summary>
        public static LanguagePack Load(string languageCode)
        {
            Uri resourceUri = new(string.Format(ResourceUriFormat, languageCode), UriKind.Absolute);
            StreamResourceInfo resource = Application.GetResourceStream(resourceUri) ?? throw new FileNotFoundException($"未找到语言包资源：Resources/Languages/{languageCode}.json");
            using (resource.Stream)
            using (StreamReader reader = new(resource.Stream, Encoding.UTF8))
            {
                string json = reader.ReadToEnd();
                return JsonSerializer.Deserialize<LanguagePack>(json, JsonOptions)
                       ?? throw new InvalidDataException($"语言包解析失败：{languageCode}");
            }
        }
    }

    /// <summary>
    /// 单个语言包的内容：当前语言的原生名称、窗口标题、右列提示文本（单个字符串，内含换行），
    /// 以及下拉框中全部语言选项在当前语言下的显示名称。
    /// </summary>
    public sealed class LanguagePack
    {
        /// <summary>当前语言自身的显示名称（如“中文（中国）”）。</summary>
        public string LanguageName { get; set; } = string.Empty;

        /// <summary>窗口标题。</summary>
        public string WindowTitle { get; set; } = string.Empty;

        /// <summary>右列操作提示文本（多行合并为一个字符串，使用 \n 换行）。</summary>
        public string HelpText { get; set; } = string.Empty;

        /// <summary>语言代码 -> 该语言下的选项显示名称。</summary>
        public Dictionary<string, string> Languages { get; set; } = new();
    }
}
