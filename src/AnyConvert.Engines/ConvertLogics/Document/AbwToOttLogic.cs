using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ABW → OTT.</summary>
public sealed class AbwToOttLogic : ConversionPairLogicBase
{
    public override string From => "abw";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ABW to OTT";
}
