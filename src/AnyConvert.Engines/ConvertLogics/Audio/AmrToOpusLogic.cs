using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → OPUS.</summary>
public sealed class AmrToOpusLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to OPUS";
}
