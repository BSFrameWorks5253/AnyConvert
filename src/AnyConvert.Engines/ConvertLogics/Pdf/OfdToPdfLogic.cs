using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for OFD → PDF.</summary>
public sealed class OfdToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ofd";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "OFD to PDF";
}
