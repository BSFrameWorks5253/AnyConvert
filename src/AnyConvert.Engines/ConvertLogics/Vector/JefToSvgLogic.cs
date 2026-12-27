using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for JEF → SVG.</summary>
public sealed class JefToSvgLogic : ConversionPairLogicBase
{
    public override string From => "jef";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "JEF to SVG";
}
