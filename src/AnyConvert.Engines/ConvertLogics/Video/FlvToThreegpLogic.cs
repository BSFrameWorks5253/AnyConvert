using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → 3GP.</summary>
public sealed class FlvToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to 3GP";
}
