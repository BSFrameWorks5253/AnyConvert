using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVG → DST.</summary>
public sealed class SvgToDstLogic : ConversionPairLogicBase
{
    public override string From => "svg";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVG to DST";
}
