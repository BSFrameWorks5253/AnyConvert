using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → APNG.</summary>
public sealed class MiffToApngLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to APNG";
}
