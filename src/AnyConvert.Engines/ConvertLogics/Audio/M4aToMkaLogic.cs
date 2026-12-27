using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4A → MKA.</summary>
public sealed class M4aToMkaLogic : ConversionPairLogicBase
{
    public override string From => "m4a";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4A to MKA";
}
