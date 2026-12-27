using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WBK → DOCX.</summary>
public sealed class WbkToDocxLogic : ConversionPairLogicBase
{
    public override string From => "wbk";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WBK to DOCX";
}
