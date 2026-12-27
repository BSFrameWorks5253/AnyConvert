using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → AMR.</summary>
public sealed class MpgToAmrLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to AMR";
}
