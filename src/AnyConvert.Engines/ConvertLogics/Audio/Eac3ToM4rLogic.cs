using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → M4R.</summary>
public sealed class Eac3ToM4rLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to M4R";
}
