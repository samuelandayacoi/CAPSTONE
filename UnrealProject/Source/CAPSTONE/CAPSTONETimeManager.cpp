#include "CAPSTONETimeManager.h"

void UCAPSTONETimeManager::Tick(float DeltaSeconds)
{
    CurrentGameMinutes += DeltaSeconds * GameMinutesPerRealSecond;
    int32 Total = FMath::FloorToInt32(CurrentGameMinutes);
    int32 Hour = (Total / 60) % 24;
    int32 Minute = Total % 60;
    if (Minute != LastMinute)
    {
        LastMinute = Minute;
        OnTimeChanged.Broadcast(Hour, Minute);
        if (Hour == 6 && Minute == 0) On6AMCheck.Broadcast();
    }
    if (CurrentGameMinutes >= DayEndHour * 60.f) SleepToNextDay();
}

void UCAPSTONETimeManager::SleepToNextDay()
{
    CurrentDay++; DayIndex = (DayIndex + 1) % 7; DayOfWeek = (EDayOfWeek)DayIndex;
    CurrentGameMinutes = DayStartHour * 60.f; OnDayChanged.Broadcast(); On6AMCheck.Broadcast();
}

void UCAPSTONETimeManager::AddGameMinutes(float Minutes) { CurrentGameMinutes += Minutes; }

FString UCAPSTONETimeManager::GetTimeString() const
{
    int32 Total = FMath::FloorToInt32(CurrentGameMinutes);
    int32 Hour = (Total / 60) % 24; int32 Minute = Total % 60;
    FString AmPm = Hour >= 12 ? TEXT("PM") : TEXT("AM");
    int32 Disp = Hour % 12; if (Disp==0) Disp=12;
    // DayOfWeek to string
    FString DayStr; switch(DayOfWeek){case EDayOfWeek::MON: DayStr="MON";break;case EDayOfWeek::TUE: DayStr="TUE";break;default: DayStr="TUE";break;}
    return FString::Printf(TEXT("%02d:%02d %s • %s"), Disp, Minute, *AmPm, *DayStr);
}

bool UCAPSTONETimeManager::IsLate(int32 SchedHour, int32 SchedMin, int32 Grace) const
{
    int32 Now = FMath::FloorToInt32(CurrentGameMinutes);
    return Now > SchedHour*60 + SchedMin + Grace;
}
int32 UCAPSTONETimeManager::MinutesUntil(int32 Hour, int32 Min) const
{
    return Hour*60+Min - FMath::FloorToInt32(CurrentGameMinutes);
}
