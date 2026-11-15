using UnityEngine;

public enum TextColor { Red, Green, Yellow };
public static class GameColors {
    // Store hex codes directly (include the '#' for easy rich text use)
    public const string Red = "#BF3100";
    public const string Green = "#84B082";
    public const string Yellow = "#F3A738";

    // Helper to convert any Unity Color to a "#RRGGBBAA" string at runtime
    public static string ToHex(Color color) {
        return "#" + ColorUtility.ToHtmlStringRGBA(color);
    }

    // Helper to convert a hex string back into a Unity Color
    public static Color FromHex(string hex) {
        if (!hex.StartsWith("#")) hex = "#" + hex;

        if (ColorUtility.TryParseHtmlString(hex, out Color color)) {
            return color;
        }
        return Color.white;
    }

    public static string GetStringColor(TextColor color) {
        if (color == TextColor.Red) {
            return Red;
        }
        else if (color == TextColor.Green) {
            return Green;
        }
        else if (color == TextColor.Yellow) {
            return Yellow;
        }
        else {
            return Red;
        }
    }
}