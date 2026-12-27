using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Excalidraw → WMF.</summary>
public sealed class ExcalidrawToWmfLogic : ConversionPairLogicBase
{
    public override string From => "excalidraw";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Excalidraw to WMF";
}
