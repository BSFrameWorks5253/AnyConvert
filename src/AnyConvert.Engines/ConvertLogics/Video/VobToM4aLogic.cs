using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → M4A.</summary>
public sealed class VobToM4aLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to M4A";
}
