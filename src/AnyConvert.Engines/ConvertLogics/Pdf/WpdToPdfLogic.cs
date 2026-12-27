using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for WPD → PDF.</summary>
public sealed class WpdToPdfLogic : ConversionPairLogicBase
{
    public override string From => "wpd";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "WPD to PDF";
}
