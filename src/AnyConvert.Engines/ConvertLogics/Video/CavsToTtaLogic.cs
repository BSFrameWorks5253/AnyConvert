using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for CAVS → TTA.</summary>
public sealed class CavsToTtaLogic : ConversionPairLogicBase
{
    public override string From => "cavs";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "CAVS to TTA";
}
