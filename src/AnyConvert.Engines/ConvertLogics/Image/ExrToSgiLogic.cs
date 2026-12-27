using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → SGI.</summary>
public sealed class ExrToSgiLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to SGI";
}
