using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → WMA.</summary>
public sealed class DtsToWmaLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to WMA";
}
