using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for JEF → PDF.</summary>
public sealed class JefToPdfLogic : ConversionPairLogicBase
{
    public override string From => "jef";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "JEF to PDF";
}
