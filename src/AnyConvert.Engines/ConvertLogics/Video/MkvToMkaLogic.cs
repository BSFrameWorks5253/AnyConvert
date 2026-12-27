using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → MKA.</summary>
public sealed class MkvToMkaLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to MKA";
}
