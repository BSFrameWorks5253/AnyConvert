using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → MOV.</summary>
public sealed class ModToMovLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to MOV";
}
