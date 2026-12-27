using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for KEPUB → PDF.</summary>
public sealed class KepubToPdfLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "KEPUB to PDF";
}
