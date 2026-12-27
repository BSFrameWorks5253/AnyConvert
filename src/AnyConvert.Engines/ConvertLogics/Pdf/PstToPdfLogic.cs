using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PST → PDF.</summary>
public sealed class PstToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pst";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PST to PDF";
}
