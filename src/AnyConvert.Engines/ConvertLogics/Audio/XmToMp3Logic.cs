using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for XM (FastTracker 2 module) → MP3.</summary>
public sealed class XmToMp3Logic : ConversionPairLogicBase
{
    public override string From => "xm";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "XM (FastTracker 2 module) to MP3";
}
