using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DOCM → PDF.</summary>
public sealed class DocmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "docm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DOCM to PDF";
}
