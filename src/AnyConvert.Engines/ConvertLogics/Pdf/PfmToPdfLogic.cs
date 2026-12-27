using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PFM → PDF.</summary>
public sealed class PfmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PFM to PDF";
}
