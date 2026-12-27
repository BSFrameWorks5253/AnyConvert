using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4V → E-AC3.</summary>
public sealed class M4vToEac3Logic : ConversionPairLogicBase
{
    public override string From => "m4v";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4V to E-AC3";
}
