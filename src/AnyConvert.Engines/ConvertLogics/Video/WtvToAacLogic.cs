using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → AAC.</summary>
public sealed class WtvToAacLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to AAC";
}
