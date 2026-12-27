using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → AAC.</summary>
public sealed class W64ToAacLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to AAC";
}
