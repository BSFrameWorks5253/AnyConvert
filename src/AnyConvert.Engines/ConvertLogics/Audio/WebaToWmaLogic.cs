using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → WMA.</summary>
public sealed class WebaToWmaLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to WMA";
}
