using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → AIFF.</summary>
public sealed class Aup4ToAiffLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to AIFF";
}
