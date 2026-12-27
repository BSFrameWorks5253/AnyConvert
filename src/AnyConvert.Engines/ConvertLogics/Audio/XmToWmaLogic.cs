using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for XM (FastTracker 2 module) → WMA.</summary>
public sealed class XmToWmaLogic : ConversionPairLogicBase
{
    public override string From => "xm";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "XM (FastTracker 2 module) to WMA";
}
