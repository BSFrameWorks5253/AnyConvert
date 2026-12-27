using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for WPS → PDF.</summary>
public sealed class WpsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "wps";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "WPS to PDF";
}
