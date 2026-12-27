using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Man page → PDF.</summary>
public sealed class ManToPdfLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Man page to PDF";
}
