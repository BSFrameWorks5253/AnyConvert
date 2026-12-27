using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → AMR.</summary>
public sealed class UsmToAmrLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to AMR";
}
