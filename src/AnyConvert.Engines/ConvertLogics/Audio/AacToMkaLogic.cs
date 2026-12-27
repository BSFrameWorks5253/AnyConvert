using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → MKA.</summary>
public sealed class AacToMkaLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to MKA";
}
