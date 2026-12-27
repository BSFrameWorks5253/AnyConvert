using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → AU.</summary>
public sealed class MovToAuLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to AU";
}
