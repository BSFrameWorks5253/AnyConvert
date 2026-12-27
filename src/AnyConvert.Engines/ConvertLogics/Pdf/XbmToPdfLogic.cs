using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for XBM → PDF.</summary>
public sealed class XbmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "XBM to PDF";
}
