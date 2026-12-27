using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for MOBI → PDF.</summary>
public sealed class MobiToPdfLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "MOBI to PDF";
}
