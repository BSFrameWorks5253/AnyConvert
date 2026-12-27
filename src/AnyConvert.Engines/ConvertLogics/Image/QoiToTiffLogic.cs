using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → TIFF.</summary>
public sealed class QoiToTiffLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to TIFF";
}
