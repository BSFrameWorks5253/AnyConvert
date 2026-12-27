using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → PFM.</summary>
public sealed class TgaToPfmLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to PFM";
}
