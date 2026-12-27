using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DOTM → PDF.</summary>
public sealed class DotmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "dotm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DOTM to PDF";
}
