using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → PFM.</summary>
public sealed class OraToPfmLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to PFM";
}
