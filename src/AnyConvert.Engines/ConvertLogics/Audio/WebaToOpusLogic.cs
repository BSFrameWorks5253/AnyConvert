using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → OPUS.</summary>
public sealed class WebaToOpusLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to OPUS";
}
