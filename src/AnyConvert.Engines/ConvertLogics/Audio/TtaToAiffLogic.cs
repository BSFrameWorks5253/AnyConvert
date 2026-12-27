using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → AIFF.</summary>
public sealed class TtaToAiffLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to AIFF";
}
