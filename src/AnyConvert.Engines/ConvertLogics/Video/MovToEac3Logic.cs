using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → E-AC3.</summary>
public sealed class MovToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to E-AC3";
}
