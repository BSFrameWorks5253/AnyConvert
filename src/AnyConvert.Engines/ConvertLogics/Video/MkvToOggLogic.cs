using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → OGG.</summary>
public sealed class MkvToOggLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to OGG";
}
