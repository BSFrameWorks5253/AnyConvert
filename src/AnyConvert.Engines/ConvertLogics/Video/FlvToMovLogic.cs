using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → MOV.</summary>
public sealed class FlvToMovLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to MOV";
}
