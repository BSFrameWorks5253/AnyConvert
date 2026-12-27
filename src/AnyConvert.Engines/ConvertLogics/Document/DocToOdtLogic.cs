using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOC → ODT.</summary>
public sealed class DocToOdtLogic : ConversionPairLogicBase
{
    public override string From => "doc";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOC to ODT";
}
