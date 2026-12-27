using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MSG → DOCX.</summary>
public sealed class MsgToDocxLogic : ConversionPairLogicBase
{
    public override string From => "msg";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MSG to DOCX";
}
