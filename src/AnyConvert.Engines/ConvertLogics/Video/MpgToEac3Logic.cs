using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → E-AC3.</summary>
public sealed class MpgToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to E-AC3";
}
