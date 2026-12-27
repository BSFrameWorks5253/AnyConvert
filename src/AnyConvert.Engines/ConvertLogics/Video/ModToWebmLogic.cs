using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → WEBM.</summary>
public sealed class ModToWebmLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to WEBM";
}
