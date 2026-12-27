using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → TTA.</summary>
public sealed class OgvToTtaLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to TTA";
}
