using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → CAF.</summary>
public sealed class RmToCafLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to CAF";
}
