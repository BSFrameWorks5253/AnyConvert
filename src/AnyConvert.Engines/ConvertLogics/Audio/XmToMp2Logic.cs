using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for XM (FastTracker 2 module) → MP2.</summary>
public sealed class XmToMp2Logic : ConversionPairLogicBase
{
    public override string From => "xm";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "XM (FastTracker 2 module) to MP2";
}
