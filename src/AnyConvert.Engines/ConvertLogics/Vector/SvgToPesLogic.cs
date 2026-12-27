using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVG → PES.</summary>
public sealed class SvgToPesLogic : ConversionPairLogicBase
{
    public override string From => "svg";
    public override string To => "pes";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVG to PES";
}
