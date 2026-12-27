using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for AI → SVG.</summary>
public sealed class AiToSvgLogic : ConversionPairLogicBase
{
    public override string From => "ai";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "AI to SVG";
}
