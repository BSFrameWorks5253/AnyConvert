using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → OPUS.</summary>
public sealed class MovToOpusLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to OPUS";
}
