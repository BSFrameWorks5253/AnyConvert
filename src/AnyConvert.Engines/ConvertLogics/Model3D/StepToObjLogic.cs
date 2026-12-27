using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STEP → OBJ.</summary>
public sealed class StepToObjLogic : ConversionPairLogicBase
{
    public override string From => "step";
    public override string To => "obj";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STEP to OBJ";
}
