using System;
using System.Collections.Generic;
using System.Diagnostics;

public class TestCollections
{
    private List<Team> _teams = new List<Team>();
    private List<string> _strings = new List<string>();
    private Dictionary<Team, ResearchTeam> _teamDict = new Dictionary<Team, ResearchTeam>();
    private Dictionary<string, ResearchTeam> _stringDict = new Dictionary<string, ResearchTeam>();

    public static ResearchTeam GenerateResearchTeam(int value)
    {
        int regNumber = value > 0 ? value : 1;
        return new ResearchTeam($"Тема_{value}", $"Організація_{value}", regNumber, TimeFrame.Year);
    }

    public TestCollections(int count)
    {
        for (int i = 1; i <= count; i++)
        {
            ResearchTeam rt = GenerateResearchTeam(i);
            Team t = rt.TeamBase;
            
            _teams.Add(t);
            _strings.Add(t.ToString());
            _teamDict.Add(t, rt);
            _stringDict.Add(t.ToString(), rt);
        }
    }

    public void MeasureSearchTimes()
    {
        if (_teams.Count == 0) return;

        ResearchTeam firstRt = GenerateResearchTeam(1);
        ResearchTeam middleRt = GenerateResearchTeam(_teams.Count / 2 + 1);
        ResearchTeam lastRt = GenerateResearchTeam(_teams.Count);
        ResearchTeam nonExistentRt = GenerateResearchTeam(_teams.Count + 1);

        _teams.Contains(firstRt.TeamBase);
        _strings.Contains(firstRt.TeamBase.ToString());
        _teamDict.ContainsKey(firstRt.TeamBase);
        _stringDict.ContainsKey(firstRt.TeamBase.ToString());
        _teamDict.ContainsValue(firstRt);

        MeasureElement("Перший елемент", firstRt.TeamBase, firstRt);
        MeasureElement("Центральний елемент", middleRt.TeamBase, middleRt);
        MeasureElement("Останній елемент", lastRt.TeamBase, lastRt);
        MeasureElement("Неіснуючий елемент", nonExistentRt.TeamBase, nonExistentRt);
    }

    private void MeasureElement(string elementName, Team key, ResearchTeam value)
    {
        Stopwatch sw = new Stopwatch();
        string keyString = key.ToString();

        sw.Restart();
        _teams.Contains(key);
        sw.Stop();
        long timeListTeam = sw.ElapsedTicks;

        sw.Restart();
        _strings.Contains(keyString);
        sw.Stop();
        long timeListString = sw.ElapsedTicks;

        sw.Restart();
        _teamDict.ContainsKey(key);
        sw.Stop();
        long timeDictKey = sw.ElapsedTicks;

        sw.Restart();
        _stringDict.ContainsKey(keyString);
        sw.Stop();
        long timeDictString = sw.ElapsedTicks;

        sw.Restart();
        _teamDict.ContainsValue(value);
        sw.Stop();
        long timeDictValue = sw.ElapsedTicks;

        Console.WriteLine($"*** {elementName} ***");
        Console.WriteLine($"List<Team> Contains:                          {timeListTeam} ticks");
        Console.WriteLine($"List<string> Contains:                        {timeListString} ticks");
        Console.WriteLine($"Dictionary<Team, ResearchTeam> ContainsKey:   {timeDictKey} ticks");
        Console.WriteLine($"Dictionary<string, ResearchTeam> ContainsKey: {timeDictString} ticks");
        Console.WriteLine($"Dictionary<Team, ResearchTeam> ContainsValue: {timeDictValue} ticks");
        Console.WriteLine();
    }
}