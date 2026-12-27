using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WMV → TTA.</summary>
public sealed class WmvToTtaLogic : ConversionPairLogicBase
{
    public override string From => "wmv";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WMV to TTA";
}
