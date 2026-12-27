using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVGZ → PS.</summary>
public sealed class SvgzToPsLogic : ConversionPairLogicBase
{
    public override string From => "svgz";
    public override string To => "ps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVGZ to PS";
}
