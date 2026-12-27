using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for SDC → PDF.</summary>
public sealed class SdcToPdfLogic : ConversionPairLogicBase
{
    public override string From => "sdc";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "SDC to PDF";
}
