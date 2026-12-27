using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Excalidraw → SVG.</summary>
public sealed class ExcalidrawToSvgLogic : ConversionPairLogicBase
{
    public override string From => "excalidraw";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Excalidraw to SVG";
}
