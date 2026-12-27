using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → WEBA.</summary>
public sealed class TakToWebaLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to WEBA";
}
