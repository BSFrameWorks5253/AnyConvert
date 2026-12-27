using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PUB → PDF.</summary>
public sealed class PubToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pub";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PUB to PDF";
}
