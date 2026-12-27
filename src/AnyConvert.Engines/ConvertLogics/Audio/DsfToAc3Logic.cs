using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → AC3.</summary>
public sealed class DsfToAc3Logic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to AC3";
}
