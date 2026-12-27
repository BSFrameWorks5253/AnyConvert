using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → ZIP.</summary>
public sealed class McworldToZipLogic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to ZIP";
}
