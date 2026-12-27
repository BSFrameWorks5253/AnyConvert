using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → M4A.</summary>
public sealed class FlcToM4aLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to M4A";
}
