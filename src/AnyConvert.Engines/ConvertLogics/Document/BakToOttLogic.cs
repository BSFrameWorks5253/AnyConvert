using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for BAK → OTT.</summary>
public sealed class BakToOttLogic : ConversionPairLogicBase
{
    public override string From => "bak";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "BAK to OTT";
}
