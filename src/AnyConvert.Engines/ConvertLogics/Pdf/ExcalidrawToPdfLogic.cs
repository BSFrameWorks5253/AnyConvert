using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Excalidraw → PDF.</summary>
public sealed class ExcalidrawToPdfLogic : ConversionPairLogicBase
{
    public override string From => "excalidraw";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Excalidraw to PDF";
}
