using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → TTA.</summary>
public sealed class FlcToTtaLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to TTA";
}
