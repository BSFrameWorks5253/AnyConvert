using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → TIFF.</summary>
public sealed class LivpToTiffLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to TIFF";
}
