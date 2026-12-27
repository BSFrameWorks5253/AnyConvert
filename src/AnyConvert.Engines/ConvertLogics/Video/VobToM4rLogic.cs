using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → M4R.</summary>
public sealed class VobToM4rLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to M4R";
}
