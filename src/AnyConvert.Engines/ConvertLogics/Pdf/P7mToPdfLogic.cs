using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for P7M → PDF.</summary>
public sealed class P7mToPdfLogic : ConversionPairLogicBase
{
    public override string From => "p7m";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "P7M to PDF";
}
