using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → IVF.</summary>
public sealed class FlvToIvfLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to IVF";
}
