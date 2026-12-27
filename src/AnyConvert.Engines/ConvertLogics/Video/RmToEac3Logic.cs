using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → E-AC3.</summary>
public sealed class RmToEac3Logic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to E-AC3";
}
