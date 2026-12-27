using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for XMind → JEF.</summary>
public sealed class XmindToJefLogic : ConversionPairLogicBase
{
    public override string From => "xmind";
    public override string To => "jef";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "XMind to JEF";
}
