using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for XMind → SVGZ.</summary>
public sealed class XmindToSvgzLogic : ConversionPairLogicBase
{
    public override string From => "xmind";
    public override string To => "svgz";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "XMind to SVGZ";
}
