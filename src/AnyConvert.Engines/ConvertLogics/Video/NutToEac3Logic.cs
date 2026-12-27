using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → E-AC3.</summary>
public sealed class NutToEac3Logic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to E-AC3";
}
