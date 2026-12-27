using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → E-AC3.</summary>
public sealed class DsfToEac3Logic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to E-AC3";
}
