static Dictionary<string, int> getBasestats()
{
    Dictionary<string, int> stats = new Dictionary<string, int>();
    stats.Add("hp", 100);
    stats.Add("defense", 5);
    stats.Add("accuracy", 50);
    stats.Add("damage", 10);
    stats.Add("damageVariation", 10);
    return stats;
}

static int scaleStat(Dictionary<string, int> statDict, string statToScale, int scaleAmount)
{
    int stat = 0;
    Dictionary<string, int> baseStats = getBasestats();
    if (statToScale == "accuracy")
    {
        stat = 100 - ((100 - statDict[statToScale]) / (2 * scaleAmount));
    }
    else
    {
        stat = statDict[statToScale] + (baseStats[statToScale] * scaleAmount);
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
    int statScalingCap = (scaling / 10) + 5;
    Dictionary<string, int> stats = getBasestats();
    while (scaling > 1)
    {
        int scaleAmount = Random.Shared.Next(1, scaling);
        if (scaleAmount > statScalingCap)
        {
            scaleAmount = statScalingCap;
        }
        if (scaleAmount > scaling)
        {
            scaleAmount = scaling;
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

static int writeAndAwaitValidAnswer(string text, List<string> validAnswers)
{
    while (true)
    {
        Console.WriteLine("----------------------------------------------------------------------");
        Console.WriteLine(text);
        for (int i = 0; i < validAnswers.Count; i++)
        {
            string alternative = validAnswers[i];
            Console.WriteLine($"{i + 1}: {alternative}");
        }
        string answerString = Console.ReadLine();
        int answerInt;
        bool AnswerIsInt = int.TryParse(answerString, out answerInt);
        if (AnswerIsInt && answerInt < validAnswers.Count + 1 && answerInt > 0)
        {
            //Console.WriteLine(AnswerInt);
            return answerInt - 1;
        }
        Console.WriteLine("That is not an option, please try again.");
    }
}





static (Dictionary<string, int>, int) beginPlayerStatUpgrading(Dictionary<string, int> playerStats, int money)
{
    while (true)
    {

        Dictionary<string, int> baseStats = getBasestats();
        string question = "What stat would you like to upgrade?";
        List<string> options = [];

        foreach (KeyValuePair<string, int> statPair in playerStats)
        {
            //Console.WriteLine(statPair.Key);
            options.Add(statPair.Key + $" (Current: {statPair.Value})");
        }
        options.Add("Stop upgrading");

        Console.WriteLine($"Current money: {money}");
        int answerInt = writeAndAwaitValidAnswer(question, options);

        if (answerInt == options.Count - 1)
        {
            return (playerStats, money);
        }
        else if (money > 0)
        {
            string statKey = getKeyFromIndex(playerStats, answerInt);
            int newStatValue = scaleStat(playerStats, statKey, 1);
            playerStats[statKey] = newStatValue;
            money -= 1;
        }
        else
        {
            Console.WriteLine("You cannot afford that.");
        }
        //return (playerStats, money);
    }
}

int round = 0;
int money = 0;
int scaling = 5;
Dictionary<string, int> playerStats = getBasestats();

while (true)
{


    (Dictionary<string, int> newPlayerStats, int newMoney) = beginPlayerStatUpgrading(playerStats, money);
    playerStats = newPlayerStats;
    money = newMoney;

    round += 1;
    scaling += round;
    money += 3;
    // Console.WriteLine("scaling:");
    // Console.WriteLine(scaling);
    // Dictionary<string, int> enemyStats = createEnemy(scaling);
    // foreach (KeyValuePair<string, int> pair in playerStats)
    // {
    //     Console.WriteLine(pair);
    // }
    // Console.ReadLine();
}


