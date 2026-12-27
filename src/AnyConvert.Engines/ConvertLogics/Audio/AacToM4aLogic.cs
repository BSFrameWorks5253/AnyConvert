using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → M4A.</summary>
public sealed class AacToM4aLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to M4A";
}
