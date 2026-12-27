using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → CAF.</summary>
public sealed class NutToCafLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to CAF";
}
