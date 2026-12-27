using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for BAK → EML.</summary>
public sealed class BakToEmlLogic : ConversionPairLogicBase
{
    public override string From => "bak";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "BAK to EML";
}
