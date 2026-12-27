using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → E-AC3.</summary>
public sealed class WtvToEac3Logic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to E-AC3";
}
