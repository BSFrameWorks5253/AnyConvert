using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → AMR.</summary>
public sealed class VobToAmrLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to AMR";
}
