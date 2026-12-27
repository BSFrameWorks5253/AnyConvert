using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → MKA.</summary>
public sealed class WmvToMkaLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to MKA";
}
