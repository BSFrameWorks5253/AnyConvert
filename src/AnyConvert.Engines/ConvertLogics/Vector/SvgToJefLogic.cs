using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVG → JEF.</summary>
public sealed class SvgToJefLogic : ConversionPairLogicBase
{
    public override string From => "svg";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVG to JEF";
}
