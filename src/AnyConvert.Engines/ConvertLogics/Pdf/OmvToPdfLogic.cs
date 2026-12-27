using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for OMV → PDF.</summary>
public sealed class OmvToPdfLogic : ConversionPairLogicBase
{
    public override string From => "omv";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "OMV to PDF";
}
