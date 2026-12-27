using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → TIFF.</summary>
public sealed class IlbmToTiffLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to TIFF";
}
