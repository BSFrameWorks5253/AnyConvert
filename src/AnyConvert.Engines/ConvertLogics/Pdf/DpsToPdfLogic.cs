using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DPS → PDF.</summary>
public sealed class DpsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "dps";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DPS to PDF";
}
