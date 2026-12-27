using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for SGI → PDF.</summary>
public sealed class SgiToPdfLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "SGI to PDF";
}
