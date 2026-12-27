using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → TTA.</summary>
public sealed class VobToTtaLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to TTA";
}
