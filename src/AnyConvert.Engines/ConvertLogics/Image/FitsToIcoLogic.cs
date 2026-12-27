using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → ICO.</summary>
public sealed class FitsToIcoLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to ICO";
}
