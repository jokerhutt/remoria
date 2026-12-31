using System;

namespace Remoria.Sim;

public enum Season
{
    Spring,
    Summer,
    Autumn,
    Winter
}

public class GameClock
{
    public const float SecondsPerHour = 25f; // one day = 8 minutes at normal speed
    public const int HoursPerDay = 24;
    public const int DaysPerSeason = 6;

    private float _elapsed;

    public int Day { get; private set; } = 1;
    public int Hour { get; private set; } = 6;

    public event Action HourPassed;
    public event Action DayPassed;
    
    public Season Season => (Season)((Day - 1) / DaysPerSeason % 4);
    public int DayOfSeason => (Day - 1) % DaysPerSeason + 1;

    public void Advance(float delta)
    {
        _elapsed += delta;
        while (_elapsed >= SecondsPerHour)
        {
            _elapsed -= SecondsPerHour;
            Hour++;
            if (Hour >= HoursPerDay)
            {
                Hour = 0;
                Day++;
                DayPassed?.Invoke();
            }
            HourPassed?.Invoke();
        }
    }





}