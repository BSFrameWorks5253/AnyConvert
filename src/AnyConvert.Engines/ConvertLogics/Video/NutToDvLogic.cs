using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → DV.</summary>
public sealed class NutToDvLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to DV";
}
