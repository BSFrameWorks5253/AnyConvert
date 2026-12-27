using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → WMA.</summary>
public sealed class AiffToWmaLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to WMA";
}
