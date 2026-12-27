using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → MKA.</summary>
public sealed class Aup4ToMkaLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to MKA";
}
