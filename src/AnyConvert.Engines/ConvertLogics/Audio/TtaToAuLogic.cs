using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → AU.</summary>
public sealed class TtaToAuLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to AU";
}
