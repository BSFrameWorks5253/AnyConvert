using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for MHTML → PDF.</summary>
public sealed class MhtmlToPdfLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "MHTML to PDF";
}
