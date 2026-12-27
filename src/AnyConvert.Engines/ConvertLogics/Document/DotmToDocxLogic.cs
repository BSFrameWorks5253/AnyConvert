using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTM → DOCX.</summary>
public sealed class DotmToDocxLogic : ConversionPairLogicBase
{
    public override string From => "dotm";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTM to DOCX";
}
