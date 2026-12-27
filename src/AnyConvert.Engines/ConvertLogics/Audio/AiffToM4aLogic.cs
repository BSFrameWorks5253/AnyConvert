using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → M4A.</summary>
public sealed class AiffToM4aLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to M4A";
}
