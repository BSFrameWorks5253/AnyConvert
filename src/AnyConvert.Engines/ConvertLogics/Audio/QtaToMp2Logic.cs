using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → MP2.</summary>
public sealed class QtaToMp2Logic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "mp2";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to MP2";
}
