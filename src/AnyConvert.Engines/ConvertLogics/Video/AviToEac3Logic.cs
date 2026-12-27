using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → E-AC3.</summary>
public sealed class AviToEac3Logic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to E-AC3";
}
