using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → AU.</summary>
public sealed class WebaToAuLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to AU";
}
