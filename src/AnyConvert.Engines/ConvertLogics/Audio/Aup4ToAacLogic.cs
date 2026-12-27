using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → AAC.</summary>
public sealed class Aup4ToAacLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to AAC";
}
