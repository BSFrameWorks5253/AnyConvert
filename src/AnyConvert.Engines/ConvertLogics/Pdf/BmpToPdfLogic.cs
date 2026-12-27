using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for BMP → PDF.</summary>
public sealed class BmpToPdfLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "BMP to PDF";
}
