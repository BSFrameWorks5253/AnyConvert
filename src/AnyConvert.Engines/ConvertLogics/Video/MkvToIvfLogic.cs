using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → IVF.</summary>
public sealed class MkvToIvfLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to IVF";
}
