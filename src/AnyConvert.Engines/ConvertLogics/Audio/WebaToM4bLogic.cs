using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → M4B.</summary>
public sealed class WebaToM4bLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to M4B";
}
