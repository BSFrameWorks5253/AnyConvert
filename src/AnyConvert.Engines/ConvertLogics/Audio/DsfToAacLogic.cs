using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → AAC.</summary>
public sealed class DsfToAacLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to AAC";
}
