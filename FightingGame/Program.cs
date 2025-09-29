using System.Security.Cryptography;
static Dictionary<string, int> getBasestats()
{
    Dictionary<string, int> stats = new Dictionary<string, int>();
    stats.Add("hp", 50);
    stats.Add("defense", 5);
    stats.Add("accuracy", 50);
    stats.Add("damage", 10);
    stats.Add("damageVariation", 20);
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

    return "Failed";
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

        // Console.WriteLine(statToScaleKey);
        // Console.WriteLine(scaleAmount);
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

static void viewEnemyStats(Dictionary<string, int> enemyStats)
{
    Console.WriteLine("-------------------------------------------------------------------------------------------");
    foreach (KeyValuePair<string, int> statPair in enemyStats)
    {
        Console.WriteLine(statPair);
    }
    Console.WriteLine("-------------------------------------------------------------------------------------------");
    Console.WriteLine("Press ENTER to continue.");
    Console.ReadLine();
}

static int calculateDamage(Dictionary<string, int> attackerStats, Dictionary<string, int> defenderStats)
{
    int baseDamage = attackerStats["damage"];
    int damageVariation = attackerStats["damageVariation"];
    int defense = defenderStats["defense"];
    int unmitigatedDamage = Random.Shared.Next(baseDamage, baseDamage + damageVariation);
    int damageDealt = unmitigatedDamage - defense;
    // Console.WriteLine((baseDamage, damageVariation, defense, unmitigatedDamage, damageDealt));
    if (damageDealt < 0)
    {
        damageDealt = 0;
    }
    return damageDealt;
}

static Boolean getHitResult(int accuracy)
{
    int requiredAccuracy = Random.Shared.Next(0, 100);
    if (accuracy >= requiredAccuracy)
    {
        return true;
    }
    else
    {
        return false;
    }

}

static Boolean fight(Dictionary<string, int> playerStats, Dictionary<string, int> enemyStats)
{
    Boolean playerTurn = false;
    while (playerStats["hp"] > 0 && enemyStats["hp"] > 0)
    {
        playerTurn = !playerTurn;
        Dictionary<string, int> attackerStats = playerStats;
        Dictionary<string, int> defenderStats = enemyStats;
        string attackerName = "Player";
        string defenderName = "Enemy";

        if (playerTurn == false)
        {
            attackerStats = enemyStats;
            defenderStats = playerStats;
            attackerName = "Enemy";
            defenderName = "Player";

        }

        Console.WriteLine("-------------------------------------------------------------------------------------------");
        Boolean didAttackerHit = getHitResult(attackerStats["accuracy"]);
        if (didAttackerHit)
        {
            int damage = calculateDamage(attackerStats, defenderStats);
            defenderStats["hp"] -= damage;
            Console.WriteLine($"{attackerName} hit, dealing {damage.ToString()} damage.");
            Console.WriteLine($"{defenderName} has {defenderStats["hp"].ToString()} hp remaining.");
        }
        else
        {
            Console.WriteLine($"{attackerName} missed, dealing no damage.");
        }
        Console.ReadLine();
    }

    return playerTurn;
}


while (true)
{
int round = 0;
int money = 0;
int scaling = 2;
Dictionary<string, int> playerStats = getBasestats();
Boolean lastFightResult = true;

    while (lastFightResult)
    {
        round += 1;
        scaling += round;
        money += 3;
        Dictionary<string, int> enemyStats = createEnemy(scaling);

        while (true)
        {
            List<string> choices = ["View enemy stats", "Upgrade stats", "Begin battle"];
            int answer = writeAndAwaitValidAnswer("What would you like to do?", choices);
            if (answer == 0)
            {
                viewEnemyStats(enemyStats);
            }
            else if (answer == 1)
            {
                (Dictionary<string, int> newPlayerStats, int newMoney) = beginPlayerStatUpgrading(playerStats, money);
                playerStats = newPlayerStats;
                money = newMoney;
            }
            else if (answer == 2)
            {
                break;
            }
        }
        int playerFullHp = playerStats["hp"];
        lastFightResult = fight(playerStats, enemyStats);
        if (lastFightResult)
        {
            Console.WriteLine("You won");
            playerStats["hp"] = playerFullHp;
        }
        else
        {
            Console.WriteLine("You lost");
            break;
        }
        Console.ReadLine();
    }
    Console.ReadLine();
    string tryAgainQuestion = "Would you like to try again?";
    List<string> tryAgainChoices = ["Yes", "No"];
    int tryAgainAnswer = writeAndAwaitValidAnswer(tryAgainQuestion, tryAgainChoices);
    if (tryAgainAnswer == 1)
    {
        break;
    }

}