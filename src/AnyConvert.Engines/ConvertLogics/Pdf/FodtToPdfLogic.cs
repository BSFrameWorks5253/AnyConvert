using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for FODT → PDF.</summary>
public sealed class FodtToPdfLogic : ConversionPairLogicBase
{
    public override string From => "fodt";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "FODT to PDF";
}
