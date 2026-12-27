using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → WEBA.</summary>
public sealed class SpxToWebaLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to WEBA";
}
