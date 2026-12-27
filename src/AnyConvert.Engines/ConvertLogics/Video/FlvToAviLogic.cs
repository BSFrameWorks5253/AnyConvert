using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → AVI.</summary>
public sealed class FlvToAviLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to AVI";
}
