using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → M4V.</summary>
public sealed class FlcToM4vLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to M4V";
}
