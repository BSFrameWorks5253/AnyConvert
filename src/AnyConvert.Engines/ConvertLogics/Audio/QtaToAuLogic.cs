using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → AU.</summary>
public sealed class QtaToAuLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to AU";
}
