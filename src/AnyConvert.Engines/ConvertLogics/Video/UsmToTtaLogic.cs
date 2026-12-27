using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → TTA.</summary>
public sealed class UsmToTtaLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to TTA";
}
