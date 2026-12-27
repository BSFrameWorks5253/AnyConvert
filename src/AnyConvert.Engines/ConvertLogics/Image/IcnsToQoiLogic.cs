using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → QOI.</summary>
public sealed class IcnsToQoiLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to QOI";
}
