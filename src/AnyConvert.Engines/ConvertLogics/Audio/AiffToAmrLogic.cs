using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → AMR.</summary>
public sealed class AiffToAmrLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to AMR";
}
