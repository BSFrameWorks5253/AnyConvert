using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → WMA.</summary>
public sealed class DsfToWmaLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to WMA";
}
