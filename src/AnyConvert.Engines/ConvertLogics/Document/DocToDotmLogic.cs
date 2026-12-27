using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOC → DOTM.</summary>
public sealed class DocToDotmLogic : ConversionPairLogicBase
{
    public override string From => "doc";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOC to DOTM";
}
