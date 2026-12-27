using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for CGM → SVG.</summary>
public sealed class CgmToSvgLogic : ConversionPairLogicBase
{
    public override string From => "cgm";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "CGM to SVG";
}
