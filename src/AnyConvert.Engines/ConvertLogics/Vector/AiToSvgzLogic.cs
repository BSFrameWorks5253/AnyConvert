using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for AI → SVGZ.</summary>
public sealed class AiToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "ai";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "AI to SVGZ";
}
