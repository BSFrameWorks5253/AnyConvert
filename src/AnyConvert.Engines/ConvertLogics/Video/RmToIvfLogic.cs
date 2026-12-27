using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → IVF.</summary>
public sealed class RmToIvfLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to IVF";
}
