using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → FLV.</summary>
public sealed class MovToFlvLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to FLV";
}
