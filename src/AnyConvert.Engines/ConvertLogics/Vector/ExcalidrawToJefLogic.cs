using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Excalidraw → JEF.</summary>
public sealed class ExcalidrawToJefLogic : ConversionPairLogicBase
{
    public override string From => "excalidraw";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Excalidraw to JEF";
}
