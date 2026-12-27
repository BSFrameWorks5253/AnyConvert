using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for BAK → ODT.</summary>
public sealed class BakToOdtLogic : ConversionPairLogicBase
{
    public override string From => "bak";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "BAK to ODT";
}
