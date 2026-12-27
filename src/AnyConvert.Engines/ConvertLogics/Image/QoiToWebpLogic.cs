using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → WEBP.</summary>
public sealed class QoiToWebpLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to WEBP";
}
