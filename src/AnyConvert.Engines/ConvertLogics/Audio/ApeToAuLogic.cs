using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → AU.</summary>
public sealed class ApeToAuLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to AU";
}
