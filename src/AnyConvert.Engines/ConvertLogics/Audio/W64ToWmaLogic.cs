using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → WMA.</summary>
public sealed class W64ToWmaLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to WMA";
}
