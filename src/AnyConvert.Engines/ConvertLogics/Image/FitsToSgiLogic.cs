using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → SGI.</summary>
public sealed class FitsToSgiLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to SGI";
}
