using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → OPUS.</summary>
public sealed class ApeToOpusLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to OPUS";
}
