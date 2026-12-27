using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → AMR.</summary>
public sealed class AviToAmrLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to AMR";
}
