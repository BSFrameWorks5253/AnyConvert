using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → AMR.</summary>
public sealed class WmaToAmrLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to AMR";
}
