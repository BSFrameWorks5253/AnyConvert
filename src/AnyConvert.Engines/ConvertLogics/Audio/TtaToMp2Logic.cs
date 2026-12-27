using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → MP2.</summary>
public sealed class TtaToMp2Logic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to MP2";
}
