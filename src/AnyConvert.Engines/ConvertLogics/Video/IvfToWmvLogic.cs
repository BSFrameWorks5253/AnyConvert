using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → WMV.</summary>
public sealed class IvfToWmvLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to WMV";
}
