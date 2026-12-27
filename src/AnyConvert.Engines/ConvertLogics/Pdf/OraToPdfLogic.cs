using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for OpenRaster → PDF.</summary>
public sealed class OraToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "OpenRaster to PDF";
}
