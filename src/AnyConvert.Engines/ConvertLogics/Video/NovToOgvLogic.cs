using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → OGV.</summary>
public sealed class NovToOgvLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to OGV";
}
