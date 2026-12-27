using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → TIFF.</summary>
public sealed class SgiToTiffLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to TIFF";
}
