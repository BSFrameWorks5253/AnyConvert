using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → TTA.</summary>
public sealed class FlvToTtaLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to TTA";
}
