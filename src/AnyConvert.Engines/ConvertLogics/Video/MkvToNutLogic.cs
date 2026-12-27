using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → NUT.</summary>
public sealed class MkvToNutLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to NUT";
}
