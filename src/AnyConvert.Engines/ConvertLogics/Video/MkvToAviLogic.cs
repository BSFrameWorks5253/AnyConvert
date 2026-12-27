using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → AVI.</summary>
public sealed class MkvToAviLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to AVI";
}
