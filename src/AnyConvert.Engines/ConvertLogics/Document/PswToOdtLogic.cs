using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pocket Word → ODT.</summary>
public sealed class PswToOdtLogic : ConversionPairLogicBase
{
    public override string From => "psw";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pocket Word to ODT";
}
