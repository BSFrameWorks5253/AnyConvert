using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for draw.io diagram → PS.</summary>
public sealed class DrawioToPsLogic : ConversionPairLogicBase
{
    public override string From => "drawio";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "draw.io diagram to PS";
}
