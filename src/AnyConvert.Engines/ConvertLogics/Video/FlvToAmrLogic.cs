using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → AMR.</summary>
public sealed class FlvToAmrLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to AMR";
}
