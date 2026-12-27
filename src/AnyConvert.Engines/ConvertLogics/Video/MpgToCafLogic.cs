using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → CAF.</summary>
public sealed class MpgToCafLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to CAF";
}
