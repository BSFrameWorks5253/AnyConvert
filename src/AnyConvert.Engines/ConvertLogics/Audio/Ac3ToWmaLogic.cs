using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → WMA.</summary>
public sealed class Ac3ToWmaLogic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to WMA";
}
