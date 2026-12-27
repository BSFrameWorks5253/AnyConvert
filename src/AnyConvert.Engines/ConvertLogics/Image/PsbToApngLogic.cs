using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → APNG.</summary>
public sealed class PsbToApngLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to APNG";
}
