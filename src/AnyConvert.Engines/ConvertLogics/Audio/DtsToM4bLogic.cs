using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → M4B.</summary>
public sealed class DtsToM4bLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to M4B";
}
