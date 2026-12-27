using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → WEBA.</summary>
public sealed class QtaToWebaLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to WEBA";
}
