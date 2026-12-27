using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOC → EML.</summary>
public sealed class DocToEmlLogic : ConversionPairLogicBase
{
    public override string From => "doc";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOC to EML";
}
