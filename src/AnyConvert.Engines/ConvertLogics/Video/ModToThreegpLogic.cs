using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → 3GP.</summary>
public sealed class ModToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to 3GP";
}
