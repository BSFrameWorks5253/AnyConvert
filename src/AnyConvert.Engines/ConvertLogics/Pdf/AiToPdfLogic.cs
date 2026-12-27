using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for AI → PDF.</summary>
public sealed class AiToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ai";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "AI to PDF";
}
