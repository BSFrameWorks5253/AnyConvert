using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Sogou dictionary → JSON.</summary>
public sealed class ScelToJsonLogic : ConversionPairLogicBase
{
    public override string From => "scel";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Sogou dictionary to JSON";
}
