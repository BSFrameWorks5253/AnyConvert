using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → AU.</summary>
public sealed class W64ToAuLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to AU";
}
