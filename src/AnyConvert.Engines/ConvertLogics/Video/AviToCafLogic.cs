using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → CAF.</summary>
public sealed class AviToCafLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to CAF";
}
