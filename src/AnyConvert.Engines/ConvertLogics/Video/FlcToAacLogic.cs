using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → AAC.</summary>
public sealed class FlcToAacLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to AAC";
}
