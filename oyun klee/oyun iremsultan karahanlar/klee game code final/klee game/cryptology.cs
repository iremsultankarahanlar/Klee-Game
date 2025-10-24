using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace klee_game
{
    class cryptology
    {
        public static string cry (string text, int key)
        {
            char[] chars = text.ToCharArray();
            string crytext = null;

            foreach (char c in chars)
            {
                crytext += Convert.ToChar(c + key);
            }
            return crytext;
        }

        public static string decry(string text, int key)
        {
            char[] chars = text.ToCharArray();
            string decrytext = null;

            foreach (char c in chars)
            {
                decrytext += Convert.ToChar(c - key);
            }
            return decrytext;
        }



    }
}
