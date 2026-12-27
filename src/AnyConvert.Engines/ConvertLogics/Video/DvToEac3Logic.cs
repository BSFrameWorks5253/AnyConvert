using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → E-AC3.</summary>
public sealed class DvToEac3Logic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to E-AC3";
}
