using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → VOB.</summary>
public sealed class MkvToVobLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to VOB";
}
