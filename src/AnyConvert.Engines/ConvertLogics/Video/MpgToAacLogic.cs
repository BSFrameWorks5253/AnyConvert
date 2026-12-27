using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → AAC.</summary>
public sealed class MpgToAacLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to AAC";
}
