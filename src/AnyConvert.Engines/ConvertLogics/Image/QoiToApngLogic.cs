using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → APNG.</summary>
public sealed class QoiToApngLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to APNG";
}
