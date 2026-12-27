using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → AC3.</summary>
public sealed class DvToAc3Logic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to AC3";
}
