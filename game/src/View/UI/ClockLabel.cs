using Godot;
using Remoria.Sim;

namespace Remoria.View.UI;

public partial class ClockLabel : Label
{
    
    private GameClock _clock;

    public void Init(GameClock clock)
    {
        _clock = clock;
        _clock.HourPassed += Render;
        Render();
    }

    private void Render()
    {
        string season = _clock.Season.ToString().ToLower();
        Text = $"{Ordinal(_clock.DayOfSeason)} day of {season}, {_clock.Hour:00}:00";
    }

    private static string Ordinal(int n)
    {
        if (n == 1) return "1st";
        if (n == 2) return "2nd";
        if (n == 3) return "3rd";
        return n + "th";
    }
    
}