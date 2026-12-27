using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOC → DOCM.</summary>
public sealed class DocToDocmLogic : ConversionPairLogicBase
{
    public override string From => "doc";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOC to DOCM";
}
