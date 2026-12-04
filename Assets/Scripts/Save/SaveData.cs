using System;
using System.Collections.Generic;

[Serializable]
public class StatSave
{
    public StatType type;
    public int level;
}

[Serializable]
public class SaveData
{
    public int stage = 1;
    public int gold;
    public List<StatSave> stats = new();
    public string[] weapons;
    public int rebirthPoints;
    public List<StatSave> rebirthStats = new();
}