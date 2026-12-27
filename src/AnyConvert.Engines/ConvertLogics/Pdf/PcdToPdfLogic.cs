using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Photo CD → PDF.</summary>
public sealed class PcdToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Photo CD to PDF";
}
