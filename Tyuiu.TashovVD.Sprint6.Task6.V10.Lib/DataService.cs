using tyuiu.cources.programming.interfaces.Sprint6;
using static System.Net.Mime.MediaTypeNames;

namespace Tyuiu.TashovVD.Sprint6.Task6.V10.Lib
{
    public class DataService : ISprint6Task6V10
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] words = text.Split(
                 new char[] { ' ', '\n', '\r', '\t' },
                 StringSplitOptions.RemoveEmptyEntries
             );

            string result = "";

            foreach (string word in words)
            {
                if (word.Contains("w"))
                {
                    result += word + ' ' + Environment.NewLine;
                }
            }

            return result.Trim();
        }
    }
}
