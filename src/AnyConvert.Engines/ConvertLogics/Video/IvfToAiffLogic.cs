using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → AIFF.</summary>
public sealed class IvfToAiffLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to AIFF";
}
