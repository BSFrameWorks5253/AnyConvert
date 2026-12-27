using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → TTA.</summary>
public sealed class AviToTtaLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to TTA";
}
