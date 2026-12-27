using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → QOI.</summary>
public sealed class JpgToQoiLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to QOI";
}
