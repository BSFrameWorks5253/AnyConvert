using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Excalidraw → SVGZ.</summary>
public sealed class ExcalidrawToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "excalidraw";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Excalidraw to SVGZ";
}
