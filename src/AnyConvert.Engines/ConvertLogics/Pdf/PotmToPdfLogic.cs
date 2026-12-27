using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for POTM → PDF.</summary>
public sealed class PotmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "potm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "POTM to PDF";
}
