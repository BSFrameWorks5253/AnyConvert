using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → TTA.</summary>
public sealed class DvToTtaLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to TTA";
}
