using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → E-AC3.</summary>
public sealed class ModToEac3Logic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to E-AC3";
}
