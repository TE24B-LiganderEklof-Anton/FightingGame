static Dictionary<string,int> getBasestats()
{
    Dictionary<string, int> stats = new Dictionary<string, int>();
    stats.Add("hp", 100);
    stats.Add("defense", 5);
    stats.Add("accuracy", 50);
    stats.Add("damage", 10);
    stats.Add("damageVariation", 10);
    return stats;
}

static int scaleStat(Dictionary<string,int> statDict, string statToScale, int scaleAmount)
{
    int stat = 0;
    Dictionary<string, int> baseStats = getBasestats();
    if (statToScale == "accuracy")
    {
        stat = 100 - ((100 - statDict[statToScale]) / (2*scaleAmount));
    }
    else
    {
        stat = statDict[statToScale] + baseStats[statToScale] * scaleAmount;
    }
    return stat;
}

static string getKeyFromIndex(Dictionary<string, int> dict, int index)
{

    int iteration = 0;
    foreach (KeyValuePair<string, int> pair in dict)
    {
        if (iteration == index)
        {
            return pair.Key;
        }
        iteration += 1;
    }
    return "failed";
}


static Dictionary<string, int> createEnemy(int scaling)
{
    int statScalingCap = 5;
    Dictionary<string, int> stats = getBasestats();
    while (scaling > 1)
    {
        int scaleAmount = Random.Shared.Next(1, scaling);
        if (scaleAmount > statScalingCap)
        {
            scaleAmount = statScalingCap;
        }
        scaling -= scaleAmount;
        int statToScaleIndex = Random.Shared.Next(stats.Count);
        string statToScaleKey = getKeyFromIndex(stats, statToScaleIndex);
        int stat = scaleStat(stats, statToScaleKey, scaleAmount);
        stats[statToScaleKey] = stat;
        Console.WriteLine(statToScaleKey);
        Console.WriteLine(scaleAmount);
    }
    return stats;
}

int round = 0;
int point = 0;
Dictionary<string, int> playerStats = getBasestats();

while (true)
{
    round += 1;
    int scaling = (round ^ 2) + 5;
    Dictionary<string, int> enemyStats = createEnemy(scaling);
    foreach (KeyValuePair<string, int> pair in enemyStats)
    {
        Console.WriteLine(pair);
    }
    Console.ReadLine();
}


