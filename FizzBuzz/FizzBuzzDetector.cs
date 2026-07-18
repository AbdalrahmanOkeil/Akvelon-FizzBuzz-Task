using System.Text;

namespace FizzBuzz
{
    public class FizzBuzzDetector
    {
        /// <summary>
        /// replaces third word with Fizz,
        /// fifth word with Buzz,
        /// fifteenth word with FizzBuzz.
        /// </summary>
        public FizzBuzzResult GetOverlappings(string input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            StringBuilder result = new StringBuilder();
            int wordidx = 0;
            int count = 0;

            for (int i = 0; i < input.Length;)
            {
                while (i < input.Length && !IsWordCharacter(input, i))
                {
                    result.Append(input[i]);
                    i++;
                }

                if (i >= input.Length)
                    break;

                StringBuilder word = new StringBuilder();
                while (i < input.Length && IsWordCharacter(input, i))
                {
                    word.Append(input[i]);
                    i++;
                }
                wordidx++;

                string replace = word.ToString();
                if(wordidx % 3 == 0 && wordidx % 5 == 0)
                {
                    replace = "FizzBuzz";
                    count++;
                }
                else if (wordidx % 3 == 0)
                {
                    replace = "Fizz";
                    count++;
                }
                else if (wordidx % 5 == 0)
                {
                    replace = "Buzz";
                    count++;
                }

                result.Append(replace);
            }
            return new FizzBuzzResult
            {
                Output = result.ToString(),
                Count = count
            };
        }

        private bool IsWordCharacter(string input, int index)
        {
            char c = input[index];

            if (char.IsLetterOrDigit(c))
                return true;

            if (c == '\'' && index > 0 && index < input.Length - 1 && char.IsLetterOrDigit(input[index - 1]) && char.IsLetterOrDigit(input[index + 1]))
            {
                return true;
            }

            return false;
        }

        //private bool IsAlphaNumeric(char c)
        //{
        //    return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9');
        //}
    }
}
