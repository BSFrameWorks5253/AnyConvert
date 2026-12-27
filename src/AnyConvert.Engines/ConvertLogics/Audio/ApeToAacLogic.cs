using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → AAC.</summary>
public sealed class ApeToAacLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to AAC";
}
