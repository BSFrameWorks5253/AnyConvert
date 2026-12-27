using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → E-AC3.</summary>
public sealed class VobToEac3Logic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to E-AC3";
}
