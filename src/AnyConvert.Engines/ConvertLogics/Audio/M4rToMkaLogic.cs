using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4R → MKA.</summary>
public sealed class M4rToMkaLogic : ConversionPairLogicBase
{
    public override string From => "m4r";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4R to MKA";
}
