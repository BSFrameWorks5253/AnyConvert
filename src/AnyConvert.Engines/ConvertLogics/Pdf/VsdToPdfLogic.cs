using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for VSD → PDF.</summary>
public sealed class VsdToPdfLogic : ConversionPairLogicBase
{
    public override string From => "vsd";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "VSD to PDF";
}
