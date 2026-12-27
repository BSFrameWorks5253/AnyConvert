using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for ET → PDF.</summary>
public sealed class EtToPdfLogic : ConversionPairLogicBase
{
    public override string From => "et";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "ET to PDF";
}
