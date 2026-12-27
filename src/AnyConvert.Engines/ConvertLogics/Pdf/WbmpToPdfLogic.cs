using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for WBMP → PDF.</summary>
public sealed class WbmpToPdfLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "WBMP to PDF";
}
