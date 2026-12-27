using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → TTA.</summary>
public sealed class WmaToTtaLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to TTA";
}
