using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → DV.</summary>
public sealed class RmToDvLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to DV";
}
