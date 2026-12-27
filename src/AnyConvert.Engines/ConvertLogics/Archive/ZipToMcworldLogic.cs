using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → Minecraft world.</summary>
public sealed class ZipToMcworldLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "mcworld";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to Minecraft world";
}
