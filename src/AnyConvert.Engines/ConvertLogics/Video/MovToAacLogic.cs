using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → AAC.</summary>
public sealed class MovToAacLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to AAC";
}
