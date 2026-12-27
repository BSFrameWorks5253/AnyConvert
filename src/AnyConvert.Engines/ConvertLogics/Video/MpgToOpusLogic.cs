using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → OPUS.</summary>
public sealed class MpgToOpusLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to OPUS";
}
