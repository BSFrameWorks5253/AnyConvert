using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for draw.io diagram → ODG.</summary>
public sealed class DrawioToOdgLogic : ConversionPairLogicBase
{
    public override string From => "drawio";
    public override string To => "odg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "draw.io diagram to ODG";
}
