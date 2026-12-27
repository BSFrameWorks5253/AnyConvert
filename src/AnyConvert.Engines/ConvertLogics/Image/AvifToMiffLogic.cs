using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → MIFF.</summary>
public sealed class AvifToMiffLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to MIFF";
}
