using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → MOV.</summary>
public sealed class MkvToMovLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to MOV";
}
