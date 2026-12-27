using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → E-AC3.</summary>
public sealed class MkvToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to E-AC3";
}
