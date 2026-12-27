using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → TTA.</summary>
public sealed class MpgToTtaLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to TTA";
}
