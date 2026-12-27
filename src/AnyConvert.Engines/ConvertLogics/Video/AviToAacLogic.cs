using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → AAC.</summary>
public sealed class AviToAacLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to AAC";
}
