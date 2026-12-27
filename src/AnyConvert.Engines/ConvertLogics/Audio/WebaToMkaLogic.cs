using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → MKA.</summary>
public sealed class WebaToMkaLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to MKA";
}
