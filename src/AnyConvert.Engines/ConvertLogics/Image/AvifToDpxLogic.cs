using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → DPX.</summary>
public sealed class AvifToDpxLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to DPX";
}
