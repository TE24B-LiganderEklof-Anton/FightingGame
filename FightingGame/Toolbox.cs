public class Toolbox
{
    public static int WriteAndAwaitValidAnswer(string text, List<string> validAnswers)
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

}
