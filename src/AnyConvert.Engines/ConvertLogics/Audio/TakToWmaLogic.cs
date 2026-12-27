using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → WMA.</summary>
public sealed class TakToWmaLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to WMA";
}
