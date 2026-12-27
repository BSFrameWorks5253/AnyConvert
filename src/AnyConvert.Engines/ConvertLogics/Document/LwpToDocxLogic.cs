using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for LWP → DOCX.</summary>
public sealed class LwpToDocxLogic : ConversionPairLogicBase
{
    public override string From => "lwp";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "LWP to DOCX";
}
