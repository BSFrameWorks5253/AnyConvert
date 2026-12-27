using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → AVIF.</summary>
public sealed class QoiToAvifLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to AVIF";
}
