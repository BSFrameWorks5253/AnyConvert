using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → E-AC3.</summary>
public sealed class UsmToEac3Logic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to E-AC3";
}
