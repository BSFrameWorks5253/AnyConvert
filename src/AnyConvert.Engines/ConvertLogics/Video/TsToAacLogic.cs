using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → AAC.</summary>
public sealed class TsToAacLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to AAC";
}
