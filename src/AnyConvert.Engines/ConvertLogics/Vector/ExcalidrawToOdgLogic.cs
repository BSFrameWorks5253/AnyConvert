using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Excalidraw → ODG.</summary>
public sealed class ExcalidrawToOdgLogic : ConversionPairLogicBase
{
    public override string From => "excalidraw";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Excalidraw to ODG";
}
