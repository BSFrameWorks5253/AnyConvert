using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for AAB (Android App Bundle) → Minecraft world.</summary>
public sealed class AabToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "aab";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "AAB (Android App Bundle) to Minecraft world";
}
