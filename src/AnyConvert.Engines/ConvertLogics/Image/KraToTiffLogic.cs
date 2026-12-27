using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → TIFF.</summary>
public sealed class KraToTiffLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to TIFF";
}
