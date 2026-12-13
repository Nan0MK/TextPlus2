using System.Globalization;
using System.Text;

namespace TextPlus2;

sealed class AppConfig
{
    public const string FileName = "TextPlus2.toml";

    public string Theme { get; set; } = "system";
    public int Zoom { get; set; } = 100;
    public bool FileTree { get; set; } = true;
    public bool FollowOpenFile { get; set; }
    public bool WordWrap { get; set; }
    public string Font { get; set; } = "jetbrains";
    public string? Warning { get; private set; }

    public static AppConfig Current { get; private set; } = new();

    public static string Directory()
    {
        var process = Environment.ProcessPath;
        if (!string.IsNullOrEmpty(process))
        {
            var name = Path.GetFileName(process);
            // dotnet run hosts the app. The file belongs next to the built app, not next to dotnet.
            if (!name.Equals("dotnet", StringComparison.OrdinalIgnoreCase)
                && !name.Equals("dotnet.exe", StringComparison.OrdinalIgnoreCase))
            {
                var dir = Path.GetDirectoryName(process);
                if (!string.IsNullOrEmpty(dir))
                    return dir;
            }
        }

        return AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }

    public static string FilePath => Path.Combine(Directory(), FileName);

    public static void Load()
    {
        var config = new AppConfig();
        Current = config;
        var path = FilePath;
        if (!File.Exists(path))
        {
            if (!config.Save())
                config.Warning = "Could not write TextPlus2.toml";
            return;
        }

        try
        {
            var text = File.ReadAllText(path);
            if (!TryApply(config, text))
                config.Warning = "Could not read TextPlus2.toml";
        }
        catch (Exception)
        {
            config.Theme = "system";
            config.Zoom = 100;
            config.FileTree = true;
            config.FollowOpenFile = false;
            config.WordWrap = false;
            config.Font = "jetbrains";
            config.Warning = "Could not read TextPlus2.toml";
        }
    }

    public bool Save()
    {
        try
        {
            var path = FilePath;
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
                System.IO.Directory.CreateDirectory(directory);

            // Rewrite the file that is already there. A second file in this folder
            // cannot be created when the program is installed under Program Files.
            var text = Serialize();
            File.WriteAllText(path, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public string Serialize()
    {
        var tree = FileTree ? "true" : "false";
        var follow = FollowOpenFile ? "true" : "false";
        var wrap = WordWrap ? "true" : "false";
        return
            "# TextPlus2 settings. This file is in the same folder as TextPlus2.\n" +
            "# The View menu writes this file. You can edit it while TextPlus2 is closed.\n" +
            "\n" +
            "# system follows the operating system. light and dark stay on that theme.\n" +
            "theme = \"" + Theme + "\"\n" +
            "\n" +
            "# 50 to 300.\n" +
            "zoom = " + Zoom.ToString(CultureInfo.InvariantCulture) + "\n" +
            "\n" +
            "file_tree = " + tree + "\n" +
            "\n" +
            "follow_open_file = " + follow + "\n" +
            "\n" +
            "word_wrap = " + wrap + "\n" +
            "\n" +
            "# jetbrains, cascadia, or plex.\n" +
            "font = \"" + Font + "\"\n";
    }

    // The file this app writes is a flat list of keys. A reader that stays inside that
    // shape does not need a reflection-based parser, which Native AOT would strip.
    private static bool TryApply(AppConfig config, string text)
    {
        var sawKey = false;
        var lines = text.Split('\n');
        foreach (var raw in lines)
        {
            var line = StripComment(raw).Trim();
            if (line.Length == 0)
                continue;
            var eq = line.IndexOf('=');
            if (eq <= 0)
                continue;
            var key = line[..eq].Trim().ToLowerInvariant();
            var value = line[(eq + 1)..].Trim();
            if (key.Length == 0 || value.Length == 0)
                continue;
            sawKey = true;
            switch (key)
            {
                case "theme":
                    config.Theme = ThemeOf(Unquote(value));
                    break;
                case "zoom":
                    config.Zoom = ZoomOf(Unquote(value));
                    break;
                case "file_tree":
                    config.FileTree = BoolOf(value, true);
                    break;
                case "follow_open_file":
                    config.FollowOpenFile = BoolOf(value, false);
                    break;
                case "word_wrap":
                    config.WordWrap = BoolOf(value, false);
                    break;
                case "font":
                    config.Font = FontOf(Unquote(value));
                    break;
            }
        }

        return sawKey || text.Trim().Length == 0;
    }

    private static string StripComment(string line)
    {
        var quote = '\0';
        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (quote != '\0')
            {
                if (c == quote)
                    quote = '\0';
                continue;
            }

            if (c is '"' or '\'')
            {
                quote = c;
                continue;
            }

            if (c == '#')
                return line[..i];
        }

        return line;
    }

    private static string Unquote(string value)
    {
        if (value.Length >= 2 && value[0] is '"' or '\'' && value[^1] == value[0])
            return value[1..^1];
        return value;
    }

    private static string ThemeOf(string text)
    {
        return text.Trim().ToLowerInvariant() switch
        {
            "light" => "light",
            "dark" => "dark",
            "system" => "system",
            _ => "system",
        };
    }

    private static int ZoomOf(string text)
    {
        if (!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var zoom))
            return 100;

        var snapped = (int)Math.Round(zoom / 10.0, MidpointRounding.AwayFromZero) * 10;
        return Math.Clamp(snapped, 50, 300);
    }

    private static bool BoolOf(string value, bool fallback)
    {
        var text = Unquote(value).Trim();
        if (text.Equals("true", StringComparison.OrdinalIgnoreCase))
            return true;
        if (text.Equals("false", StringComparison.OrdinalIgnoreCase))
            return false;
        return fallback;
    }

    private static string FontOf(string text)
    {
        return text.Trim().ToLowerInvariant() switch
        {
            "jetbrains" => "jetbrains",
            "cascadia" => "cascadia",
            "plex" => "plex",
            _ => "jetbrains",
        };
    }
}
