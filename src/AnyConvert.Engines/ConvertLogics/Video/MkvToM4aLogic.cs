using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → M4A.</summary>
public sealed class MkvToM4aLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to M4A";
}
