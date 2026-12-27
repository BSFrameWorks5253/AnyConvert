using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → AIFF.</summary>
public sealed class QtaToAiffLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to AIFF";
}
