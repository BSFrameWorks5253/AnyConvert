using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Excalidraw → PES.</summary>
public sealed class ExcalidrawToPesLogic : ConversionPairLogicBase
{
    public override string From => "excalidraw";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Excalidraw to PES";
}
