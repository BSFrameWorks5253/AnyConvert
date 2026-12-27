using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → WMA.</summary>
public sealed class MovToWmaLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to WMA";
}
