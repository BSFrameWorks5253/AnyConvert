using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for ClarisWorks → PDF.</summary>
public sealed class CwkToPdfLogic : ConversionPairLogicBase
{
    public override string From => "cwk";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "ClarisWorks to PDF";
}
