using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for OTS → PDF.</summary>
public sealed class OtsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ots";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "OTS to PDF";
}
