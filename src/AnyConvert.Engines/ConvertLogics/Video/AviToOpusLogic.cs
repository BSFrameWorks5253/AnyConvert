using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → OPUS.</summary>
public sealed class AviToOpusLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to OPUS";
}
