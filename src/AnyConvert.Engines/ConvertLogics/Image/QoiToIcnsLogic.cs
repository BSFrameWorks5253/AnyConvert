using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → ICNS.</summary>
public sealed class QoiToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to ICNS";
}
