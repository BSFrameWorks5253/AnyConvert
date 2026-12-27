using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → AVIF.</summary>
public sealed class ApngToAvifLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to AVIF";
}
