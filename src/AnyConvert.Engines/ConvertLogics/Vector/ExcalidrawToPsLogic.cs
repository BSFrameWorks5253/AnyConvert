using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Excalidraw → PS.</summary>
public sealed class ExcalidrawToPsLogic : ConversionPairLogicBase
{
    public override string From => "excalidraw";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Excalidraw to PS";
}
