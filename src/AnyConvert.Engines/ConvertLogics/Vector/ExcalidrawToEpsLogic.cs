using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for Excalidraw → EPS.</summary>
public sealed class ExcalidrawToEpsLogic : ConversionPairLogicBase
{
    public override string From => "excalidraw";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "Excalidraw to EPS";
}
