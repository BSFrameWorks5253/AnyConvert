using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → OPUS.</summary>
public sealed class OgvToOpusLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to OPUS";
}
