using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → AMR.</summary>
public sealed class ModToAmrLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to AMR";
}
