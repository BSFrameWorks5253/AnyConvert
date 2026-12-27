using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → OPUS.</summary>
public sealed class NutToOpusLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to OPUS";
}
