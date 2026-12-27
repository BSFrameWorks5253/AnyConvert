using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOC → DOTX.</summary>
public sealed class DocToDotxLogic : ConversionPairLogicBase
{
    public override string From => "doc";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOC to DOTX";
}
