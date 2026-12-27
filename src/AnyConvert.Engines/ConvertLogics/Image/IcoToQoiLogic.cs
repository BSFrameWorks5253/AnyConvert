using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → QOI.</summary>
public sealed class IcoToQoiLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to QOI";
}
