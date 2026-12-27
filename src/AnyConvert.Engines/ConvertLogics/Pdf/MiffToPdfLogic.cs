using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for MIFF → PDF.</summary>
public sealed class MiffToPdfLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "MIFF to PDF";
}
