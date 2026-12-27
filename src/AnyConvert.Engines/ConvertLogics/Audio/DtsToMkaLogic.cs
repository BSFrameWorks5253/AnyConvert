using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → MKA.</summary>
public sealed class DtsToMkaLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to MKA";
}
