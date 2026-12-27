using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → M4B.</summary>
public sealed class AacToM4bLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to M4B";
}
