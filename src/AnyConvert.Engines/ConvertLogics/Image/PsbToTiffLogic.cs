using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → TIFF.</summary>
public sealed class PsbToTiffLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to TIFF";
}
