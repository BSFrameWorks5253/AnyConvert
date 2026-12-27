using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → AVIF.</summary>
public sealed class SgiToAvifLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to AVIF";
}
