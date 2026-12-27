using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → PPM.</summary>
public sealed class QoiToPpmLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to PPM";
}
