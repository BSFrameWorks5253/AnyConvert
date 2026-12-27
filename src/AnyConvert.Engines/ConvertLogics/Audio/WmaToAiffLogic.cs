using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → AIFF.</summary>
public sealed class WmaToAiffLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to AIFF";
}
