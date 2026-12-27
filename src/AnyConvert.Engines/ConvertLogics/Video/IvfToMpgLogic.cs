using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → MPEG.</summary>
public sealed class IvfToMpgLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to MPEG";
}
