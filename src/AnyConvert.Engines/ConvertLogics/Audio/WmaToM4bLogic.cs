using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → M4B.</summary>
public sealed class WmaToM4bLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to M4B";
}
