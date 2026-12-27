using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVG → PS.</summary>
public sealed class SvgToPsLogic : ConversionPairLogicBase
{
    public override string From => "svg";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVG to PS";
}
