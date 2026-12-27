using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for PLT → SVG.</summary>
public sealed class PltToSvgLogic : ConversionPairLogicBase
{
    public override string From => "plt";
    public override string To => "svg";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "PLT to SVG";
}
