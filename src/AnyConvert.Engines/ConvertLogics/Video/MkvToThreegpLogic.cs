using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → 3GP.</summary>
public sealed class MkvToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to 3GP";
}
