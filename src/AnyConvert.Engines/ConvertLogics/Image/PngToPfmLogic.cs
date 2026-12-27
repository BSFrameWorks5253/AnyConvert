using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → PFM.</summary>
public sealed class PngToPfmLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to PFM";
}
