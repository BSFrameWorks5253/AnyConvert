using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → AMR.</summary>
public sealed class MkvToAmrLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to AMR";
}
