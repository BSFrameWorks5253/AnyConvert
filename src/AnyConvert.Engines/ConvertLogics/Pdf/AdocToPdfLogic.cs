using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for AsciiDoc → PDF.</summary>
public sealed class AdocToPdfLogic : ConversionPairLogicBase
{
    public override string From => "adoc";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "AsciiDoc to PDF";
}
