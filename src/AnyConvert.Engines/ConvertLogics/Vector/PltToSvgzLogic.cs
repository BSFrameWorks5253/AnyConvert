using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PLT → SVGZ.</summary>
public sealed class PltToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "plt";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PLT to SVGZ";
}
