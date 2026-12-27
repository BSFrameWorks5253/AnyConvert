using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → AVI.</summary>
public sealed class ModToAviLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to AVI";
}
