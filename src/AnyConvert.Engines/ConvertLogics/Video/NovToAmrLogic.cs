using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → AMR.</summary>
public sealed class NovToAmrLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to AMR";
}
