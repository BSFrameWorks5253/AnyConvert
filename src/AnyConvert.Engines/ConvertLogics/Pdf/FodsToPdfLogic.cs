using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for FODS → PDF.</summary>
public sealed class FodsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "fods";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "FODS to PDF";
}
