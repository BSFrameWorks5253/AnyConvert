using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STEP → glTF.</summary>
public sealed class StepToGltfLogic : ConversionPairLogicBase
{
    public override string From => "step";
    public override string To => "gltf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STEP to glTF";
}
