using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → TTA.</summary>
public sealed class NutToTtaLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to TTA";
}
