using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → BMP.</summary>
public sealed class QoiToBmpLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to BMP";
}
