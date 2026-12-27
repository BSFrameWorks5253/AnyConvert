using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → E-AC3.</summary>
public sealed class IvfToEac3Logic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to E-AC3";
}
