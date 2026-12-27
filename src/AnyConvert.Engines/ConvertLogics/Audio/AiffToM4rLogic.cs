using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → M4R.</summary>
public sealed class AiffToM4rLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to M4R";
}
