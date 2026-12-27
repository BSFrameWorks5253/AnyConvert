using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → WEBA.</summary>
public sealed class AiffToWebaLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to WEBA";
}
