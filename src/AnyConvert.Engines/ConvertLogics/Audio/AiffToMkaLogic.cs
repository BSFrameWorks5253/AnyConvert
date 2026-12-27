using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → MKA.</summary>
public sealed class AiffToMkaLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to MKA";
}
