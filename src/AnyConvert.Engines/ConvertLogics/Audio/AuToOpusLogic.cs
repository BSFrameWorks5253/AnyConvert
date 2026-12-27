using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → OPUS.</summary>
public sealed class AuToOpusLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to OPUS";
}
