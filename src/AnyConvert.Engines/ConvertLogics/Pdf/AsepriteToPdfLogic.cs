using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Aseprite → PDF.</summary>
public sealed class AsepriteToPdfLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Aseprite to PDF";
}
