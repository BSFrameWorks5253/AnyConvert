using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → AIFF.</summary>
public sealed class ApeToAiffLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to AIFF";
}
