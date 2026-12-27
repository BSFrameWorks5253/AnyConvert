using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → AAC.</summary>
public sealed class NutToAacLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to AAC";
}
