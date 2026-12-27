using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → CAF.</summary>
public sealed class NovToCafLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to CAF";
}
