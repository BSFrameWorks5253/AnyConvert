using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → MKA.</summary>
public sealed class SpxToMkaLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to MKA";
}
