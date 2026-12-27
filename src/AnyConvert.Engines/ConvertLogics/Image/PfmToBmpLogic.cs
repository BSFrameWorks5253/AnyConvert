using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → BMP.</summary>
public sealed class PfmToBmpLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to BMP";
}
