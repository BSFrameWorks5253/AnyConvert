using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for SVG → WMF.</summary>
public sealed class SvgToWmfLogic : ConversionPairLogicBase
{
    public override string From => "svg";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "SVG to WMF";
}
