using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → PCX.</summary>
public sealed class QoiToPcxLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to PCX";
}
