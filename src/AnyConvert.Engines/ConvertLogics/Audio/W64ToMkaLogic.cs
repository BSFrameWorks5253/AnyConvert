using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for W64 → MKA.</summary>
public sealed class W64ToMkaLogic : ConversionPairLogicBase
{
    public override string From => "w64";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "W64 to MKA";
}
