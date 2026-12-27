using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → MOV.</summary>
public sealed class WmvToMovLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to MOV";
}
