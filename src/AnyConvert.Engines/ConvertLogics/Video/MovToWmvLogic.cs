using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → WMV.</summary>
public sealed class MovToWmvLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to WMV";
}
