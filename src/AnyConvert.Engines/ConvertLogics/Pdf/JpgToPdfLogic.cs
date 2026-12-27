using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for JPG → PDF.</summary>
public sealed class JpgToPdfLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "JPG to PDF";
}
