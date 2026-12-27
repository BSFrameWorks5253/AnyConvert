using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → AIFF.</summary>
public sealed class TakToAiffLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to AIFF";
}
