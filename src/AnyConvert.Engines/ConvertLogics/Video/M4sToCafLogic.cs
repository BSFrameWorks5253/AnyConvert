using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → CAF.</summary>
public sealed class M4sToCafLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to CAF";
}
