using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → OPUS.</summary>
public sealed class Aup4ToOpusLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to OPUS";
}
