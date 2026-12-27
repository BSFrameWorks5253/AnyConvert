using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → MP3.</summary>
public sealed class QtaToMp3Logic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "mp3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to MP3";
}
