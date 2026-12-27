using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → WEBA.</summary>
public sealed class WmaToWebaLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to WEBA";
}
