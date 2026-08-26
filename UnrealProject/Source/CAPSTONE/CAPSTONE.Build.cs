// CAPSTONE.Build.cs - Unreal 5.5 C++ module for IT Working Student Simulator
// Port of Unity C# managers: Time, Weather, Transport, PC, Work, Academic to UE C++

using UnrealBuildTool;

public class CAPSTONE : ModuleRules
{
    public CAPSTONE(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PublicDependencyModuleNames.AddRange(new string[] {
            "Core", "CoreUObject", "Engine", "InputCore",
            "EnhancedInput", // UE5 Enhanced Input (replaces Unity Input)
            "UMG", // For Casio Watch HUD
            "Niagara", // For Rain VFX (replaces ParticleSystem)
            "AIModule"
        });
        PrivateDependencyModuleNames.AddRange(new string[] {
            "RenderCore", "RHI"
        });
    }
}
