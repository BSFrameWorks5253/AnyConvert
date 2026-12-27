using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → CAF.</summary>
public sealed class MkvToCafLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to CAF";
}
