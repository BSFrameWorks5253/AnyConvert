using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for draw.io diagram → PES.</summary>
public sealed class DrawioToPesLogic : ConversionPairLogicBase
{
    public override string From => "drawio";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "draw.io diagram to PES";
}
