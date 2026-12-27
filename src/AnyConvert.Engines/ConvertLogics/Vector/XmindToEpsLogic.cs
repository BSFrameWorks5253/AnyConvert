using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for XMind → EPS.</summary>
public sealed class XmindToEpsLogic : ConversionPairLogicBase
{
    public override string From => "xmind";
    public override string To => "eps";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "XMind to EPS";
}
