using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → WMA.</summary>
public sealed class AacToWmaLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to WMA";
}
