using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → AIFF.</summary>
public sealed class SpxToAiffLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to AIFF";
}
