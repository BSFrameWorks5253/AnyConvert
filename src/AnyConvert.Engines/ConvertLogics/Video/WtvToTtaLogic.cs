using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → TTA.</summary>
public sealed class WtvToTtaLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to TTA";
}
