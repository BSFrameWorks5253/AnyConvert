using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → CAF.</summary>
public sealed class WmaToCafLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to CAF";
}
