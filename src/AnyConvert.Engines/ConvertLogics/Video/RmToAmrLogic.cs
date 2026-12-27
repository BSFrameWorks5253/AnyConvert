using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → AMR.</summary>
public sealed class RmToAmrLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to AMR";
}
