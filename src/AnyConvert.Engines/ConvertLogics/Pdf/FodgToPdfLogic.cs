using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for FODG → PDF.</summary>
public sealed class FodgToPdfLogic : ConversionPairLogicBase
{
    public override string From => "fodg";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "FODG to PDF";
}
