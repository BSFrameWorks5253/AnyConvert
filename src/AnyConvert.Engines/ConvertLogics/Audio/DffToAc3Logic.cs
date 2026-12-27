using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → AC3.</summary>
public sealed class DffToAc3Logic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to AC3";
}
