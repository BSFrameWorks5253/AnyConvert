using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → XBM.</summary>
public sealed class ApngToXbmLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to XBM";
}
