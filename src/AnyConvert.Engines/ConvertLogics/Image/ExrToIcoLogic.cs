using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → ICO.</summary>
public sealed class ExrToIcoLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to ICO";
}
