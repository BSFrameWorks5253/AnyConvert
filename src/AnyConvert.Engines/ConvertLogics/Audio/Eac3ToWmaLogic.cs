using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → WMA.</summary>
public sealed class Eac3ToWmaLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to WMA";
}
