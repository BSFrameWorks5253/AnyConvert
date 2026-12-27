using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → WMA.</summary>
public sealed class OpusToWmaLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to WMA";
}
