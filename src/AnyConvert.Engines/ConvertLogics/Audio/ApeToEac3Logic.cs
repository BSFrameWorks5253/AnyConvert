using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → E-AC3.</summary>
public sealed class ApeToEac3Logic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to E-AC3";
}
