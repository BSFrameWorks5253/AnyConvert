using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → AC3.</summary>
public sealed class M4sToAc3Logic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to AC3";
}
