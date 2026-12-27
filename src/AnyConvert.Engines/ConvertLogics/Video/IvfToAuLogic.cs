using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → AU.</summary>
public sealed class IvfToAuLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to AU";
}
