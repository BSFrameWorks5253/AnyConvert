using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → MKA.</summary>
public sealed class WmaToMkaLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to MKA";
}
