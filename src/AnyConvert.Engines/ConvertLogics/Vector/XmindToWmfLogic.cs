using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for XMind → WMF.</summary>
public sealed class XmindToWmfLogic : ConversionPairLogicBase
{
    public override string From => "xmind";
    public override string To => "wmf";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "XMind to WMF";
}
