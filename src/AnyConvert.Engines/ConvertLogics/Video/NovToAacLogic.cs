using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → AAC.</summary>
public sealed class NovToAacLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to AAC";
}
