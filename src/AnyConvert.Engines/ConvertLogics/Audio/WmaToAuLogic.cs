using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → AU.</summary>
public sealed class WmaToAuLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to AU";
}
