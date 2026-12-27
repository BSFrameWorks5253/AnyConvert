using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pocket Word → OTT.</summary>
public sealed class PswToOttLogic : ConversionPairLogicBase
{
    public override string From => "psw";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pocket Word to OTT";
}
