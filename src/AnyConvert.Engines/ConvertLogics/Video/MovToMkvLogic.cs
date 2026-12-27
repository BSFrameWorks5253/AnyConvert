using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → MKV.</summary>
public sealed class MovToMkvLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to MKV";
}
