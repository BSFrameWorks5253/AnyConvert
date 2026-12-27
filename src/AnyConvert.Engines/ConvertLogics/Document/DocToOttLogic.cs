using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOC → OTT.</summary>
public sealed class DocToOttLogic : ConversionPairLogicBase
{
    public override string From => "doc";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOC to OTT";
}
