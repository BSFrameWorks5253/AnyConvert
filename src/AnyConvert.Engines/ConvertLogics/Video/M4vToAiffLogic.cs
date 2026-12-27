using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4V → AIFF.</summary>
public sealed class M4vToAiffLogic : ConversionPairLogicBase
{
    public override string From => "m4v";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4V to AIFF";
}
