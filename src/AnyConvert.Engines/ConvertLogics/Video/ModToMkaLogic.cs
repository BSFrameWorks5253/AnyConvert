using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → MKA.</summary>
public sealed class ModToMkaLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to MKA";
}
