using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4R → OPUS.</summary>
public sealed class M4rToOpusLogic : ConversionPairLogicBase
{
    public override string From => "m4r";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4R to OPUS";
}
