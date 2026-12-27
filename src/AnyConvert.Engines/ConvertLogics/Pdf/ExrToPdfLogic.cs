using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for OpenEXR → PDF.</summary>
public sealed class ExrToPdfLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "OpenEXR to PDF";
}
