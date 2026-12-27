using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for CGM → PDF.</summary>
public sealed class CgmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "cgm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "CGM to PDF";
}
