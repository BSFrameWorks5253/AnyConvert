using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → OGG.</summary>
public sealed class DsfToOggLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to OGG";
}
