using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → M4B.</summary>
public sealed class AiffToM4bLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to M4B";
}
