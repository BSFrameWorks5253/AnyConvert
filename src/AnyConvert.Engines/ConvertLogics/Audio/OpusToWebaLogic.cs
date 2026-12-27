using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → WEBA.</summary>
public sealed class OpusToWebaLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to WEBA";
}
