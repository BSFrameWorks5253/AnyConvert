using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPD → DOCX.</summary>
public sealed class WpdToDocxLogic : ConversionPairLogicBase
{
    public override string From => "wpd";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPD to DOCX";
}
