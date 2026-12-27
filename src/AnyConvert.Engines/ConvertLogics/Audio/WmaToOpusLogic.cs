using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → OPUS.</summary>
public sealed class WmaToOpusLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to OPUS";
}
