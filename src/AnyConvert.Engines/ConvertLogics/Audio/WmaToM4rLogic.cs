using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → M4R.</summary>
public sealed class WmaToM4rLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to M4R";
}
