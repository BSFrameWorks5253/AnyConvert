using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Obsidian Canvas → PDF.</summary>
public sealed class CanvasToPdfLogic : ConversionPairLogicBase
{
    public override string From => "canvas";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Obsidian Canvas to PDF";
}
