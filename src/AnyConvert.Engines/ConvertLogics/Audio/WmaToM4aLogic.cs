using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → M4A.</summary>
public sealed class WmaToM4aLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to M4A";
}
