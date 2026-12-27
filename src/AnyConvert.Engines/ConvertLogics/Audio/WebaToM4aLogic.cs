using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → M4A.</summary>
public sealed class WebaToM4aLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to M4A";
}
