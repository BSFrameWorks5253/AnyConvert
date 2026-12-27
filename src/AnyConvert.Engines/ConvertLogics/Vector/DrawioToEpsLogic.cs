using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for draw.io diagram → EPS.</summary>
public sealed class DrawioToEpsLogic : ConversionPairLogicBase
{
    public override string From => "drawio";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "draw.io diagram to EPS";
}
