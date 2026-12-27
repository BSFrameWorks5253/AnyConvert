using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → ACT (Adobe Color Table).</summary>
public sealed class ScelToActLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to ACT (Adobe Color Table)";
}
