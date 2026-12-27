using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → WMA.</summary>
public sealed class MkaToWmaLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to WMA";
}
