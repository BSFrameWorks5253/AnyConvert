using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → E-AC3.</summary>
public sealed class DffToEac3Logic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to E-AC3";
}
