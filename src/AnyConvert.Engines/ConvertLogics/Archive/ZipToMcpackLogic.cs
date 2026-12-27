using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → Minecraft pack.</summary>
public sealed class ZipToMcpackLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "mcpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to Minecraft pack";
}
