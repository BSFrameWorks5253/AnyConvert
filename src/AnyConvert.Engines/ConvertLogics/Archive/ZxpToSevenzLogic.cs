using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → 7Z.</summary>
public sealed class ZxpToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to 7Z";
}
