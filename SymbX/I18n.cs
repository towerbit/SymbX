using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Threading;

namespace SymbX
{
    /// <summary>
    /// 应用国际化支持，资源文件位于 Localization/Strings.resx 与 Localization/Strings.zh-CN.resx，
    /// 并直接作为嵌入资源保存在 SymbX.exe 中，无需额外的语言资源文件或卫星程序集。
    /// </summary>
    internal static class I18n
    {
        public const string English = "en-US";
        public const string ChineseSimplified = "zh-CN";

        private const string ResourceBaseName = "SymbX.Localization.Strings";

        private static readonly Assembly _assembly = typeof(I18n).Assembly;
        private static readonly Dictionary<string, string> _englishStrings =
            LoadStringTable(ResourceBaseName + ".resources");
        private static readonly Dictionary<string, string> _chineseStrings =
            LoadStringTable(ResourceBaseName + ".zh-CN.resources");

        private static string _currentLanguage = English;

        public static string CurrentLanguage => _currentLanguage;

        private static Dictionary<string, string> LoadStringTable(string resourceName)
        {
            var table = new Dictionary<string, string>(StringComparer.Ordinal);
            using (var stream = _assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    return table;

                using (var reader = new ResourceReader(stream))
                {
                    var enumerator = reader.GetEnumerator();
                    while (enumerator.MoveNext())
                    {
                        var key = enumerator.Key as string;
                        var value = enumerator.Value as string;
                        if (key != null && value != null)
                            table[key] = value;
                    }
                }
            }
            return table;
        }

        public static void SetLanguage(string language)
        {
            if (!string.Equals(language, ChineseSimplified, StringComparison.OrdinalIgnoreCase) ||
                _chineseStrings.Count == 0)
                language = English;
            _currentLanguage = language;

            var culture = new CultureInfo(language);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }

        public static string Get(string key)
        {
            var table = _currentLanguage == ChineseSimplified ? _chineseStrings : _englishStrings;
            if (table.TryGetValue(key, out var value))
                return value;
            if (_englishStrings.TryGetValue(key, out value))
                return value;
            return key;
        }

        public static string Format(string key, params object[] args)
        {
            return string.Format(CultureInfo.GetCultureInfo(_currentLanguage), Get(key), args);
        }
    }
}
