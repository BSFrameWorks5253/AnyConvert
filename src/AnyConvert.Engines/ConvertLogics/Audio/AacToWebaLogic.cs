using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → WEBA.</summary>
public sealed class AacToWebaLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to WEBA";
}
