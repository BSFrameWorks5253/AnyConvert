using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → M4R.</summary>
public sealed class DsfToM4rLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to M4R";
}
