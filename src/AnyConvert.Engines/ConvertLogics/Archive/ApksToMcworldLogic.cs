using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for APKS (Android split APKs) → Minecraft world.</summary>
public sealed class ApksToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "apks";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "APKS (Android split APKs) to Minecraft world";
}
