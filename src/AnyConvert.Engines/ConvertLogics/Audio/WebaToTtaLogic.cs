using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → TTA.</summary>
public sealed class WebaToTtaLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to TTA";
}
