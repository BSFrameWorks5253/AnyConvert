using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → M4V.</summary>
public sealed class MkvToM4vLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to M4V";
}
