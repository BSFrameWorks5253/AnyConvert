using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for XM (FastTracker 2 module) → AAC.</summary>
public sealed class XmToAacLogic : ConversionPairLogicBase
{
    public override string From => "xm";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "XM (FastTracker 2 module) to AAC";
}
