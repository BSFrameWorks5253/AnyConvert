using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → AU.</summary>
public sealed class TakToAuLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to AU";
}
