using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → OPUS.</summary>
public sealed class MkaToOpusLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to OPUS";
}
