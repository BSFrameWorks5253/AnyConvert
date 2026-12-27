using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → E-AC3.</summary>
public sealed class NovToEac3Logic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to E-AC3";
}
