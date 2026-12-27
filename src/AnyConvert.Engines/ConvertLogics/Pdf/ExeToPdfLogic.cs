using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Windows program icon (EXE, DLL) → PDF.</summary>
public sealed class ExeToPdfLogic : ConversionPairLogicBase
{
    public override string From => "exe";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Windows program icon (EXE, DLL) to PDF";
}
