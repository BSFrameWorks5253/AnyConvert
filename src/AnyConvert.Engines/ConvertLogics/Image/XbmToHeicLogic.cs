using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → HEIC.</summary>
public sealed class XbmToHeicLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to HEIC";
}
