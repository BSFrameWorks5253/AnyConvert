using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for CDR → PDF.</summary>
public sealed class CdrToPdfLogic : ConversionPairLogicBase
{
    public override string From => "cdr";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "CDR to PDF";
}
