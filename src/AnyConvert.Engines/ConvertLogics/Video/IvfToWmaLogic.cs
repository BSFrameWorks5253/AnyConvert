using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → WMA.</summary>
public sealed class IvfToWmaLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to WMA";
}
