using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PS → SVG.</summary>
public sealed class PsToSvgLogic : ConversionPairLogicBase
{
    public override string From => "ps";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PS to SVG";
}
