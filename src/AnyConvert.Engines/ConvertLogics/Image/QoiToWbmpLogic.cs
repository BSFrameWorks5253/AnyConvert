using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → WBMP.</summary>
public sealed class QoiToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to WBMP";
}
