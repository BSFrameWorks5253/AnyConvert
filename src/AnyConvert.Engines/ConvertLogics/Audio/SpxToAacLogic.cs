using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → AAC.</summary>
public sealed class SpxToAacLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to AAC";
}
