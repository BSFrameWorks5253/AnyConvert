using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → AMR.</summary>
public sealed class WmvToAmrLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to AMR";
}
