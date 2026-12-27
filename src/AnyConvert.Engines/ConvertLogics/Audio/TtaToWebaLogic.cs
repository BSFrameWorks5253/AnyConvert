using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → WEBA.</summary>
public sealed class TtaToWebaLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to WEBA";
}
