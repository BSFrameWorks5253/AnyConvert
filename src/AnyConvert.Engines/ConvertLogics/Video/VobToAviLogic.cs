using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → AVI.</summary>
public sealed class VobToAviLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to AVI";
}
