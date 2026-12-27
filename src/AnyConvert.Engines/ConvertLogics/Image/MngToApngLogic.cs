using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → APNG.</summary>
public sealed class MngToApngLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to APNG";
}
