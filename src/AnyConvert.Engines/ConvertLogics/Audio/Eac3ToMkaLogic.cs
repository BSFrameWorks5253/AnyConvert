using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → MKA.</summary>
public sealed class Eac3ToMkaLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to MKA";
}
