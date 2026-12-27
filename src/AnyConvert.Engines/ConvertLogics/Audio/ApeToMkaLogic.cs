using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → MKA.</summary>
public sealed class ApeToMkaLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to MKA";
}
