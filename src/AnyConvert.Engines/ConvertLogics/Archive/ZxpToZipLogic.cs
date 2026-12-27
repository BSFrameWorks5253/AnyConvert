using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → ZIP.</summary>
public sealed class ZxpToZipLogic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to ZIP";
}
