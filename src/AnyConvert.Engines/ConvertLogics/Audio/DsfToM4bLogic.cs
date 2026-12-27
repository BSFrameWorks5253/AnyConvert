using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → M4B.</summary>
public sealed class DsfToM4bLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to M4B";
}
