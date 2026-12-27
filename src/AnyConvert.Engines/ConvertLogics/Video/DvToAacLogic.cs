using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → AAC.</summary>
public sealed class DvToAacLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to AAC";
}
