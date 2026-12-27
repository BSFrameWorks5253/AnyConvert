using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → M4A.</summary>
public sealed class ApeToM4aLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to M4A";
}
