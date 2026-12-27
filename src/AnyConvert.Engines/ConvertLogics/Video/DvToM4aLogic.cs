using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → M4A.</summary>
public sealed class DvToM4aLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to M4A";
}
