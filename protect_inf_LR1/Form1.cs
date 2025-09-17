using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace protect_inf_LR1
{
    public partial class Form1 : Form
    {
        private const int sizeOfBlock = 128; //у DES розмір блоку 64 біт, але оскільки в unicode символ удвічі довше, то збільшимо блок теж удвічі
        private const int sizeOfChar = 16; //розмір одного символу (in Unicode 16 bit)

        private const int shiftKey = 2; //зсув ключа 

        private const int quantityOfRounds = 16; //кількість

        string[] Blocks; //самі блоки у двійковому форматі

        public Form1()
        {
            InitializeComponent();
        }

        //шифрування
        private void buttonEncrypt_Click(object sender, EventArgs e)
        {
            if (textBoxEncodeKeyWord.Text.Length > 0)
            {
                string s = "";

                string key = textBoxEncodeKeyWord.Text;

                StreamReader sr = new StreamReader("in.txt");

                while (!sr.EndOfStream)
                {
                    s += sr.ReadLine();
                }

                sr.Close();

                s = StringToRightLength(s);

                CutStringIntoBlocks(s);

                key = CorrectKeyWord(key, s.Length / (2 * Blocks.Length));
                textBoxEncodeKeyWord.Text = key;
                key = StringToBinaryFormat(key);

                for (int j = 0; j < quantityOfRounds; j++)
                {
                    for (int i = 0; i < Blocks.Length; i++)
                        Blocks[i] = EncodeDES_One_Round(Blocks[i], key);

                    key = KeyToNextRound(key);
                }

                key = KeyToPrevRound(key);
                
                textBoxDecodeKeyWord.Text = StringFromBinaryToNormalFormat(key);
                
                string result = "";

                for (int i = 0; i < Blocks.Length; i++)
                        result += Blocks[i];

                StreamWriter sw = new StreamWriter("out1.txt");
                sw.WriteLine(StringFromBinaryToNormalFormat(result));
                sw.Close();

                Process.Start("out1.txt");
            }
            else
                MessageBox.Show("Введіть ключове слово!");
        }

        //дешифруємо
        private void buttonDecipher_Click(object sender, EventArgs e)
        {
            if (textBoxDecodeKeyWord.Text.Length > 0)
            {
                string s = "";

                string key = StringToBinaryFormat(textBoxDecodeKeyWord.Text);

                StreamReader sr = new StreamReader("out1.txt");

                while (!sr.EndOfStream)
                {
                    s += sr.ReadLine();
                }

                sr.Close();

                s = StringToBinaryFormat(s);

                CutBinaryStringIntoBlocks(s);

                for (int j = 0; j < quantityOfRounds; j++)
                {
                    for (int i = 0; i < Blocks.Length; i++)
                        Blocks[i] = DecodeDES_One_Round(Blocks[i], key);

                    key = KeyToPrevRound(key);
                }

                key = KeyToNextRound(key);

                textBoxEncodeKeyWord.Text = StringFromBinaryToNormalFormat(key);

                string result = "";

                for (int i = 0; i < Blocks.Length; i++)
                    result += Blocks[i];

                StreamWriter sw = new StreamWriter("out2.txt");
                sw.WriteLine(StringFromBinaryToNormalFormat(result));
                sw.Close();

                Process.Start("out2.txt");
            }
            else
                MessageBox.Show("Введіть ключове слово!");
        }

        //доводимо рядок до розміру, щоб ділилася на sizeOfBlock
        private string StringToRightLength(string input)
        {
            while (((input.Length * sizeOfChar) % sizeOfBlock) != 0)
                input += "#";

            return input;
        }

        //розбиття звичайного рядка на блоки
        private void CutStringIntoBlocks(string input)
        {
            Blocks = new string[(input.Length * sizeOfChar) / sizeOfBlock];

            int lengthOfBlock = input.Length / Blocks.Length;

            for (int i = 0; i < Blocks.Length; i++)
            {
                Blocks[i] = input.Substring(i * lengthOfBlock, lengthOfBlock);
                Blocks[i] = StringToBinaryFormat(Blocks[i]);
            }
        }

        //розбиття двійкового рядка на блоки
        private void CutBinaryStringIntoBlocks(string input)
        {
            Blocks = new string[input.Length / sizeOfBlock];

            int lengthOfBlock = input.Length / Blocks.Length;

            for (int i = 0; i < Blocks.Length; i++)
                Blocks[i] = input.Substring(i * lengthOfBlock, lengthOfBlock);
        }

        //перетворення рядка у двійковий формат
        private string StringToBinaryFormat(string input)
        {
            string output = "";

            for (int i = 0; i < input.Length; i++)
            {
                string char_binary = Convert.ToString(input[i], 2);

                while (char_binary.Length < sizeOfChar)
                    char_binary = "0" + char_binary;

                output += char_binary;
            }

            return output;
        }

        //доводимо довжину ключа до потрібної
        private string CorrectKeyWord(string input, int lengthKey)
        {
            if (input.Length > lengthKey)
                input = input.Substring(0, lengthKey);
            else
                while (input.Length < lengthKey)
                    input = "0" + input;

            return input;
        }

        //шифрування DES один раунд
        private string EncodeDES_One_Round(string input, string key)
        {
            string L = input.Substring(0, input.Length / 2);
            string R = input.Substring(input.Length / 2, input.Length / 2);

            return (R + XOR(L, f(R, key)));
        }

        //дешрування DES один раунд
        private string DecodeDES_One_Round(string input, string key)
        {
            string L = input.Substring(0, input.Length / 2);
            string R = input.Substring(input.Length / 2, input.Length / 2);

            return (XOR(f(L, key), R) + L);
        }

        //XOR двох рядків із двійковими даними
        private string XOR(string s1, string s2)
        {
            string result = "";

            for (int i = 0; i < s1.Length; i++)
            {
                bool a = Convert.ToBoolean(Convert.ToInt32(s1[i].ToString()));
                bool b = Convert.ToBoolean(Convert.ToInt32(s2[i].ToString()));

                if (a ^ b)
                    result += "1";
                else
                    result += "0";
            }
            return result;
        }

        //Шифруюча функція f. в даному випадку це XOR
        private string f(string s1, string s2)
        {
            return XOR(s1, s2);
        }

        //обчислення ключа для наступного шифрування. циклічний зсув >> 2
        private string KeyToNextRound(string key)
        {
            for (int i = 0; i < shiftKey; i++)
            {
                key = key[key.Length - 1] + key;
                key = key.Remove(key.Length - 1);
            }

            return key;
        }

        //обчислення ключа для наступного раунду розшифрування. циклічний зсув << 2
        private string KeyToPrevRound(string key)
        {
            for (int i = 0; i < shiftKey; i++)
            {
                key = key + key[0];
                key = key.Remove(0, 1);
            }

            return key;
        }

        //перекладаємо рядок із двійковими даними у символьний формат
        private string StringFromBinaryToNormalFormat(string input)
        {
            string output = "";

            while (input.Length > 0)
            {
                string char_binary = input.Substring(0, sizeOfChar);
                input = input.Remove(0, sizeOfChar);

                int a = 0;
                int degree = char_binary.Length - 1;

                foreach (char c in char_binary)
                    a += Convert.ToInt32(c.ToString()) * (int)Math.Pow(2, degree--);

                output += ((char)a).ToString();
            }

            return output;
        }






    }
}
