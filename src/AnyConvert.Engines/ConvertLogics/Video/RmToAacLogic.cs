using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → AAC.</summary>
public sealed class RmToAacLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to AAC";
}
