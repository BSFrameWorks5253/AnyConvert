using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ABW → EML.</summary>
public sealed class AbwToEmlLogic : ConversionPairLogicBase
{
    public override string From => "abw";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ABW to EML";
}
