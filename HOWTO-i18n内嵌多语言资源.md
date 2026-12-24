# SymbX i18n：内嵌多语言资源读取说明

SymbX 的英文和简体中文文本直接作为嵌入资源保存在 `SymbX.exe` 中，不生成 `zh-CN\SymbX.resources.dll` 卫星程序集，也不需要在运行时释放语言文件。

核心代码位于 `SymbX/I18n.cs`，资源声明位于 `SymbX/SymbX.csproj`。

## 1. 在 csproj 中声明为嵌入资源

`SymbX/SymbX.csproj` 第 66-70 行：

```xml
<EmbeddedResource Include="Localization\Strings.resx" />
<EmbeddedResource Include="Localization\Strings.zh-CN.resx">
  <DependentUpon>Strings.resx</DependentUpon>
  <WithCulture>false</WithCulture>
</EmbeddedResource>
```

`EmbeddedResource` 会让 MSBuild 把 `.resx` 编译成二进制 `.resources` 并嵌入 `SymbX.exe`。

`<WithCulture>false</WithCulture>` 阻止 MSBuild 把中文资源拆成 `zh-CN\SymbX.resources.dll`，让它也进入主程序集。

编译后，`SymbX.exe` 里的资源名是：

```text
SymbX.Localization.Strings.resources
SymbX.Localization.Strings.zh-CN.resources
```

命名规则是：根命名空间 + 目录 + 文件名 + `.resources`。

## 2. 从程序集中读取嵌入资源

`SymbX/I18n.cs` 第 19-25 行：

```csharp
private const string ResourceBaseName = "SymbX.Localization.Strings";

private static readonly Assembly _assembly = typeof(I18n).Assembly;
private static readonly Dictionary<string, string> _englishStrings =
    LoadStringTable(ResourceBaseName + ".resources");
private static readonly Dictionary<string, string> _chineseStrings =
    LoadStringTable(ResourceBaseName + ".zh-CN.resources");
```

这里传入的两个名称就是上面嵌入到 `SymbX.exe` 中的两个资源名。静态字段在第一次访问 `I18n` 时加载一次。

真正的读取发生在 `SymbX/I18n.cs` 第 31-52 行：

```csharp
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
```

关键调用：

```csharp
_assembly.GetManifestResourceStream(resourceName)
```

它直接从当前程序集（也就是 `SymbX.exe`）中打开指定名称的嵌入资源流，不需要访问磁盘上的 `zh-CN` 目录。

`ResourceReader` 再把二进制 `.resources` 里的键值对逐条读出来，放进 `Dictionary<string, string>`。

## 3. 根据当前语言查词典

`SymbX/I18n.cs` 第 54-64 行：

```csharp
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
```

切换语言只是改变 `_currentLanguage`。

取文本在 `SymbX/I18n.cs` 第 66-74 行：

```csharp
public static string Get(string key)
{
    var table = _currentLanguage == ChineseSimplified ? _chineseStrings : _englishStrings;
    if (table.TryGetValue(key, out var value))
        return value;
    if (_englishStrings.TryGetValue(key, out value))
        return value;
    return key;
}
```

界面代码里调用：

```csharp
I18n.Get("MenuFile");
```

实际就是从 `_englishStrings` 或 `_chineseStrings` 这两个字典里按 `key` 取文本；中文缺键时会回落到英文，英文也没有就返回键名本身。

`Format` 也是先 `Get(key)`，再用当前语言格式化带占位符的文本：

```csharp
public static string Format(string key, params object[] args)
{
    return string.Format(CultureInfo.GetCultureInfo(_currentLanguage), Get(key), args);
}
```

## 4. 整体链路

```text
Strings.resx / Strings.zh-CN.resx
        ↓ MSBuild 编译为 .resources 并嵌入 SymbX.exe
SymbX.Localization.Strings[.zh-CN].resources
        ↓ I18n.LoadStringTable() 用 GetManifestResourceStream + ResourceReader 读取
Dictionary<string, string>
        ↓ I18n.Get("key") 按当前语言查表
界面文本
```

## 5. 如何验证资源已嵌入主程序集

可以在 PowerShell 中查看程序集清单资源名：

```powershell
powershell.exe -NoProfile -Command "[Reflection.Assembly]::LoadFrom('C:\Users\liutao\source\repos\SymbX\SymbX\bin\Debug\SymbX.exe').GetManifestResourceNames()"
```

预期包含：

```text
SymbX.Localization.Strings.resources
SymbX.Localization.Strings.zh-CN.resources
```

并且输出目录中不再需要单独的 `zh-CN\SymbX.resources.dll`。
