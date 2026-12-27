using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for SNB → PDF.</summary>
public sealed class SnbToPdfLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "SNB to PDF";
}
