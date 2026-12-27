using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for CBT → PDF.</summary>
public sealed class CbtToPdfLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "CBT to PDF";
}
