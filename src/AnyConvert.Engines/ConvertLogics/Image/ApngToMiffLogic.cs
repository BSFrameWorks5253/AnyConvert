using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → MIFF.</summary>
public sealed class ApngToMiffLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to MIFF";
}
