using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → MP2.</summary>
public sealed class AuToMp2Logic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to MP2";
}
