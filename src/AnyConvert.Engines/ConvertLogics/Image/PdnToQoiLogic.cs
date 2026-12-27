using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → QOI.</summary>
public sealed class PdnToQoiLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to QOI";
}
