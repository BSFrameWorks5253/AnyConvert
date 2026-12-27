using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → M4B.</summary>
public sealed class FlvToM4bLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to M4B";
}
