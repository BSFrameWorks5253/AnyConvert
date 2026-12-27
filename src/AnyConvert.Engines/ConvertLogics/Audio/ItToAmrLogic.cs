using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for IT (Impulse Tracker module) → AMR.</summary>
public sealed class ItToAmrLogic : ConversionPairLogicBase
{
    public override string From => "it";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "IT (Impulse Tracker module) to AMR";
}
