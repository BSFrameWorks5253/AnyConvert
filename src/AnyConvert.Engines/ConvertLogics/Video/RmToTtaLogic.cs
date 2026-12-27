using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → TTA.</summary>
public sealed class RmToTtaLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to TTA";
}
