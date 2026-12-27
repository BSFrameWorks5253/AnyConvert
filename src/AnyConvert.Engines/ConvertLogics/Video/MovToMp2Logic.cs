using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → MP2.</summary>
public sealed class MovToMp2Logic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to MP2";
}
