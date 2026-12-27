using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → AAC.</summary>
public sealed class MkaToAacLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to AAC";
}
