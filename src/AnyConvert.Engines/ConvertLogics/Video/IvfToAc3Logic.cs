using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → AC3.</summary>
public sealed class IvfToAc3Logic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to AC3";
}
