using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → PFM.</summary>
public sealed class GifToPfmLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to PFM";
}
