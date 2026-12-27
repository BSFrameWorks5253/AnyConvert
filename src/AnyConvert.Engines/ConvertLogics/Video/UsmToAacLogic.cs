using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → AAC.</summary>
public sealed class UsmToAacLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to AAC";
}
