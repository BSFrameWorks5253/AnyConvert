using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → AC3.</summary>
public sealed class TtaToAc3Logic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to AC3";
}
