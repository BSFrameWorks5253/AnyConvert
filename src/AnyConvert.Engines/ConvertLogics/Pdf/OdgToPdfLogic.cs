using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for ODG → PDF.</summary>
public sealed class OdgToPdfLogic : ConversionPairLogicBase
{
    public override string From => "odg";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "ODG to PDF";
}
