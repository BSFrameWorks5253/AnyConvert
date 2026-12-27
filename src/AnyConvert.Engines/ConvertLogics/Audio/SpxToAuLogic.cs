using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → AU.</summary>
public sealed class SpxToAuLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to AU";
}
