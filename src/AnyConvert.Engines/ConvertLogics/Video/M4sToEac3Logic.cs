using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → E-AC3.</summary>
public sealed class M4sToEac3Logic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to E-AC3";
}
