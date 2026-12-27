using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → OGV.</summary>
public sealed class IvfToOgvLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to OGV";
}
