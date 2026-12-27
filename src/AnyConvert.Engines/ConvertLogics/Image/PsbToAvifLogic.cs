using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → AVIF.</summary>
public sealed class PsbToAvifLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to AVIF";
}
