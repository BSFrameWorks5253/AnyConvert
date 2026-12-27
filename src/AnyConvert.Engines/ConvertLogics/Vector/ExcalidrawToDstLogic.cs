using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Excalidraw → DST.</summary>
public sealed class ExcalidrawToDstLogic : ConversionPairLogicBase
{
    public override string From => "excalidraw";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Excalidraw to DST";
}
