using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → MKA.</summary>
public sealed class DsfToMkaLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to MKA";
}
