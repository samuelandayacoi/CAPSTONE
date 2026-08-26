// CAPSTONEPCSystem.h - Port of Unity PCSystem.cs:118
// Potato 0.7x -> Dream 2.0x, durability, break, shop
#pragma once
#include "CoreMinimal.h"
#include "UObject/NoExportTypes.h"
#include "CAPSTONEPCSystem.generated.h"

UENUM(BlueprintType) enum class EPCTier : uint8 { PotatoLaptop, FixedLaptop, BudgetDesktop, StudySetupDual, DreamRGB };

UCLASS(Blueprintable)
class CAPSTONE_API UCAPSTONEPCSystem : public UObject
{
    GENERATED_BODY()
public:
    UPROPERTY(BlueprintReadOnly) EPCTier CurrentTier = EPCTier::PotatoLaptop;
    UPROPERTY(BlueprintReadOnly) float Durability = 100.f;
    UPROPERTY(BlueprintReadOnly) bool bIsBroken = false;
    UPROPERTY(BlueprintReadOnly) int32 TimesUsed = 0;

    UFUNCTION(BlueprintPure) bool CanUsePC() const { return !bIsBroken && Durability>0; }
    UFUNCTION(BlueprintPure) float GetSpeedMultiplier() const;
    UFUNCTION(BlueprintCallable) void UsePCForTask();
    UFUNCTION(BlueprintCallable) bool TryUpgrade(EPCTier Target);
    UFUNCTION(BlueprintCallable) bool TryRepair();
    UFUNCTION(BlueprintPure) int32 GetCost(EPCTier Tier) const;
};
