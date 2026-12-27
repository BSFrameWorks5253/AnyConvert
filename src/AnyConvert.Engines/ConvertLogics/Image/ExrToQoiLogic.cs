using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → QOI.</summary>
public sealed class ExrToQoiLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to QOI";
}
