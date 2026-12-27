using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Vector;

/// <summary>Conversion logic script for XMind → DST.</summary>
public sealed class XmindToDstLogic : ConversionPairLogicBase
{
    public override string From => "xmind";
    public override string To => "dst";
    public override FormatCategory Category => FormatCategory.Vector;
    public override string DisplayName => "XMind to DST";
}
