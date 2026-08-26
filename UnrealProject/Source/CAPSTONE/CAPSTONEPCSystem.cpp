#include "CAPSTONEPCSystem.h"
#include "CAPSTONEGameMode.h" // For GameManager access

float UCAPSTONEPCSystem::GetSpeedMultiplier() const
{
    switch(CurrentTier){
        case EPCTier::PotatoLaptop: return 0.7f;
        case EPCTier::FixedLaptop: return 1.0f;
        case EPCTier::BudgetDesktop: return 1.3f;
        case EPCTier::StudySetupDual: return 1.6f;
        case EPCTier::DreamRGB: return 2.0f;
        default: return 1.f;
    }
}
int32 UCAPSTONEPCSystem::GetCost(EPCTier Tier) const
{
    switch(Tier){
        case EPCTier::FixedLaptop: return 300;
        case EPCTier::BudgetDesktop: return 1500;
        case EPCTier::StudySetupDual: return 3500;
        case EPCTier::DreamRGB: return 6000;
        default: return 0;
    }
}
void UCAPSTONEPCSystem::UsePCForTask()
{
    if(bIsBroken) return;
    TimesUsed++; Durability -= 0.5f;
    if(Durability<20.f && FMath::FRand()<0.1f) bIsBroken=true;
    if(Durability<0) Durability=0;
}
bool UCAPSTONEPCSystem::TryUpgrade(EPCTier Target)
{
    if((int32)Target <= (int32)CurrentTier) return false;
    // Money check via GameMode (see CAPSTONEGameMode.h)
    return true; // Simplified - Blueprint will handle money
}
bool UCAPSTONEPCSystem::TryRepair()
{
    if(!bIsBroken && Durability>50) return false;
    bIsBroken=false; Durability=100.f; return true;
}
