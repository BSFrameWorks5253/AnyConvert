using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → PCX.</summary>
public sealed class AvifToPcxLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to PCX";
}
