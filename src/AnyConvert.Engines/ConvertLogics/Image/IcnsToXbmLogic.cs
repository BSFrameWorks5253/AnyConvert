using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → XBM.</summary>
public sealed class IcnsToXbmLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to XBM";
}
