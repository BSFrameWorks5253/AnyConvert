using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for T602 → OTT.</summary>
public sealed class Six02ToOttLogic : ConversionPairLogicBase
{
    public override string From => "602";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "T602 to OTT";
}
