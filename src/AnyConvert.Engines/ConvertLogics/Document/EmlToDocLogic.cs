using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for EML → DOC.</summary>
public sealed class EmlToDocLogic : ConversionPairLogicBase
{
    public override string From => "eml";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "EML to DOC";
}
