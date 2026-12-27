using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → QOI.</summary>
public sealed class SgiToQoiLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to QOI";
}
