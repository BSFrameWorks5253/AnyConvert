using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPS → DOCX.</summary>
public sealed class WpsToDocxLogic : ConversionPairLogicBase
{
    public override string From => "wps";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPS to DOCX";
}
