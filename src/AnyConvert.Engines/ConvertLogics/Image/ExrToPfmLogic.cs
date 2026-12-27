using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → PFM.</summary>
public sealed class ExrToPfmLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to PFM";
}
