using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for draw.io diagram → PDF.</summary>
public sealed class DrawioToPdfLogic : ConversionPairLogicBase
{
    public override string From => "drawio";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "draw.io diagram to PDF";
}
