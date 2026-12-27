using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → QOI.</summary>
public sealed class ApngToQoiLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to QOI";
}
