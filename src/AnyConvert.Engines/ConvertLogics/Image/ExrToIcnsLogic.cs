using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → ICNS.</summary>
public sealed class ExrToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to ICNS";
}
