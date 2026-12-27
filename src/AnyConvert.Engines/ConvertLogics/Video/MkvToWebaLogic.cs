using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → WEBA.</summary>
public sealed class MkvToWebaLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to WEBA";
}
