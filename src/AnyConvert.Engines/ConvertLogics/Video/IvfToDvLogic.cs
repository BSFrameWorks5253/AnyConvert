using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → DV.</summary>
public sealed class IvfToDvLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to DV";
}
