using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for LWP → PDF.</summary>
public sealed class LwpToPdfLogic : ConversionPairLogicBase
{
    public override string From => "lwp";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "LWP to PDF";
}
