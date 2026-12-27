using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → TTA.</summary>
public sealed class MkvToTtaLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to TTA";
}
