using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → AVIF.</summary>
public sealed class MiffToAvifLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to AVIF";
}
