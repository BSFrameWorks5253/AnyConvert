using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ABW → ODT.</summary>
public sealed class AbwToOdtLogic : ConversionPairLogicBase
{
    public override string From => "abw";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ABW to ODT";
}
