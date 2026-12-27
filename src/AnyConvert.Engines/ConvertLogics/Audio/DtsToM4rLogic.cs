using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → M4R.</summary>
public sealed class DtsToM4rLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to M4R";
}
