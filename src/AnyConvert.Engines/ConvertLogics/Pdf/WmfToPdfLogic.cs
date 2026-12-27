using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for WMF → PDF.</summary>
public sealed class WmfToPdfLogic : ConversionPairLogicBase
{
    public override string From => "wmf";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "WMF to PDF";
}
