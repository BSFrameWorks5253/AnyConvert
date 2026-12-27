using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for ODG → SVG.</summary>
public sealed class OdgToSvgLogic : ConversionPairLogicBase
{
    public override string From => "odg";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "ODG to SVG";
}
