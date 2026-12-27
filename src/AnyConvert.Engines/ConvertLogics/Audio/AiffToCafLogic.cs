using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → CAF.</summary>
public sealed class AiffToCafLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to CAF";
}
