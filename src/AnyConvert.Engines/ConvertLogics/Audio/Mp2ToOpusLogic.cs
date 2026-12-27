using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP2 → OPUS.</summary>
public sealed class Mp2ToOpusLogic : ConversionPairLogicBase
{
    public override string From => "mp2";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP2 to OPUS";
}
