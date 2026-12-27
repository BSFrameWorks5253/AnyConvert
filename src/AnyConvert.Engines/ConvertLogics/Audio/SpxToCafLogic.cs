using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → CAF.</summary>
public sealed class SpxToCafLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to CAF";
}
