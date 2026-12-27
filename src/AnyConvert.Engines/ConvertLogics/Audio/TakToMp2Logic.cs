using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → MP2.</summary>
public sealed class TakToMp2Logic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to MP2";
}
