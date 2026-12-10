using System;

/// <summary>
/// Traduce el nombre de un GameObject de bloque a su instrucción canónica.
/// Acepta nombres en inglés y en español, y sufijos de Unity como
/// " (1)" o "(Clone)": "Move (1)(Clone)" -> "Move", "RotarDerecha (1)" -> "TurnRight".
/// Antes se usaba name.Split("(")[0], que dejaba un espacio al final ("Move ")
/// y producía KeyNotFoundException en los diccionarios.
/// </summary>
public static class InstructionNames
{
    public const string Move = "Move";
    public const string TurnLeft = "TurnLeft";
    public const string TurnRight = "TurnRight";
    public const string Stop = "Stop";
    public const string Repeat = "Repeat";

    /// <returns>Move, TurnLeft, TurnRight, Stop, Repeat, o null si el nombre no es una instrucción.</returns>
    public static string Normalize(string gameObjectName)
    {
        if (string.IsNullOrEmpty(gameObjectName)) return null;

        string baseName = gameObjectName.Split('(')[0].Trim();

        switch (baseName.ToLowerInvariant())
        {
            case "move":
            case "avanzar":
                return Move;
            case "turnleft":
            case "rotarizquierda":
                return TurnLeft;
            case "turnright":
            case "rotarderecha":
                return TurnRight;
            case "stop":
            case "detener":
                return Stop;
            case "repeat":
            case "repetir":
                return Repeat;
            default:
                return null;
        }
    }

    public static bool TryParse<TEnum>(string gameObjectName, out TEnum action) where TEnum : struct, Enum
    {
        action = default;
        string canonical = Normalize(gameObjectName);
        return canonical != null && Enum.TryParse(canonical, out action);
    }
}
