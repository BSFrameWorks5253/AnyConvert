using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → E-AC3.</summary>
public sealed class TtaToEac3Logic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to E-AC3";
}
