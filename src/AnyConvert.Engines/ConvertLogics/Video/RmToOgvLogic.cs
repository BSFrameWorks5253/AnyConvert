using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → OGV.</summary>
public sealed class RmToOgvLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to OGV";
}
