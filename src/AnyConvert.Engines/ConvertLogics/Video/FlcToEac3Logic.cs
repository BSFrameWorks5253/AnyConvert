using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → E-AC3.</summary>
public sealed class FlcToEac3Logic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to E-AC3";
}
