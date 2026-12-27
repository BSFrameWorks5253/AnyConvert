using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → AIFF.</summary>
public sealed class ModToAiffLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to AIFF";
}
