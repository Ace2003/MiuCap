namespace MiaoCap.Core;

[Flags]
public enum HotkeyModifiers
{
    None = 0,
    Alt = 1,
    Control = 2,
    Shift = 4,
    Win = 8
}

public readonly record struct HotkeyDefinition(HotkeyModifiers Modifiers, int Key)
{
    public static HotkeyDefinition Parse(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Hotkey cannot be empty.", nameof(value));
        }

        var modifiers = HotkeyModifiers.None;
        var key = 0;
        var parts = value.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var part in parts)
        {
            switch (part.ToLowerInvariant())
            {
                case "ctrl":
                case "control":
                    modifiers |= HotkeyModifiers.Control;
                    continue;
                case "alt":
                    modifiers |= HotkeyModifiers.Alt;
                    continue;
                case "shift":
                    modifiers |= HotkeyModifiers.Shift;
                    continue;
                case "win":
                case "meta":
                    modifiers |= HotkeyModifiers.Win;
                    continue;
            }

            if (key != 0)
            {
                throw new FormatException($"Hotkey contains more than one key: {value}");
            }

            key = ParseKey(part);
        }

        if (key == 0)
        {
            throw new FormatException($"Hotkey does not contain a key: {value}");
        }

        return new HotkeyDefinition(modifiers, key);
    }

    public override string ToString()
    {
        var parts = new List<string>(4);
        if (Modifiers.HasFlag(HotkeyModifiers.Control)) parts.Add("Ctrl");
        if (Modifiers.HasFlag(HotkeyModifiers.Alt)) parts.Add("Alt");
        if (Modifiers.HasFlag(HotkeyModifiers.Shift)) parts.Add("Shift");
        if (Modifiers.HasFlag(HotkeyModifiers.Win)) parts.Add("Win");
        parts.Add(KeyName(Key));
        return string.Join("+", parts);
    }

    private static int ParseKey(string value)
    {
        if (value.Length == 1 && char.IsLetterOrDigit(value[0]))
        {
            return char.ToUpperInvariant(value[0]);
        }

        if (value.StartsWith("F", StringComparison.OrdinalIgnoreCase)
            && int.TryParse(value[1..], out var functionKey)
            && functionKey is >= 1 and <= 24)
        {
            return 0x70 + functionKey - 1;
        }

        return value.ToLowerInvariant() switch
        {
            "esc" or "escape" => 0x1B,
            "enter" or "return" => 0x0D,
            "space" => 0x20,
            "tab" => 0x09,
            "delete" or "del" => 0x2E,
            "home" => 0x24,
            "end" => 0x23,
            "pageup" => 0x21,
            "pagedown" => 0x22,
            "insert" => 0x2D,
            "up" => 0x26,
            "down" => 0x28,
            "left" => 0x25,
            "right" => 0x27,
            _ => throw new FormatException($"Unsupported hotkey key: {value}")
        };
    }

    private static string KeyName(int key)
    {
        if (key is >= 'A' and <= 'Z' or >= '0' and <= '9')
        {
            return ((char)key).ToString();
        }

        if (key is >= 0x70 and <= 0x87)
        {
            return "F" + (key - 0x70 + 1);
        }

        return key switch
        {
            0x1B => "Esc",
            0x0D => "Enter",
            0x20 => "Space",
            0x09 => "Tab",
            0x2E => "Delete",
            0x24 => "Home",
            0x23 => "End",
            0x21 => "PageUp",
            0x22 => "PageDown",
            0x2D => "Insert",
            0x26 => "Up",
            0x28 => "Down",
            0x25 => "Left",
            0x27 => "Right",
            _ => $"Key{key}"
        };
    }
}
