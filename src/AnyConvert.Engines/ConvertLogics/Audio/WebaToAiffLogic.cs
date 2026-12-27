using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → AIFF.</summary>
public sealed class WebaToAiffLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to AIFF";
}
