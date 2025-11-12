using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace VigenereCipher
{
    public partial class MainWindow : Window
    {
        private const string RUSSIAN_ALPHABET = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

        public MainWindow()
        {
            InitializeComponent();
            MethodComboBox.SelectedIndex = 0;
            DecryptMethodComboBox.SelectedIndex = 0;
        }

        private void EncryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string originalText = OriginalTextTextBox.Text.Trim();
                string key = KeyTextBox.Text.Trim();
                string method = (MethodComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

                if (string.IsNullOrEmpty(originalText))
                {
                    MessageBox.Show("Введите текст для шифрования");
                    return;
                }

                if (string.IsNullOrEmpty(key))
                {
                    MessageBox.Show("Введите ключ для шифрования");
                    return;
                }

                string encryptedText = "";

                switch (method)
                {
                    case "Шифр Виженера":
                        encryptedText = VigenereProcess(originalText, key, true);
                        break;
                    case "Шифр Цезаря":
                        if (int.TryParse(key, out int shift))
                            encryptedText = CaesarProcess(originalText, shift, true);
                        else
                            throw new Exception("Для шифра Цезаря ключ должен быть числом");
                        break;
                    default:
                        encryptedText = VigenereProcess(originalText, key, true);
                        break;
                }

                EncryptedTextTextBox.Text = encryptedText;
                EncryptedForDecryptTextBox.Text = encryptedText;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при шифровании: {ex.Message}");
            }
        }

        private void DecryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string encryptedText = EncryptedForDecryptTextBox.Text.Trim();
                string key = DecryptKeyTextBox.Text.Trim();
                string method = (DecryptMethodComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

                if (string.IsNullOrEmpty(encryptedText))
                {
                    MessageBox.Show("Введите зашифрованный текст");
                    return;
                }

                if (string.IsNullOrEmpty(key))
                {
                    MessageBox.Show("Введите ключ для расшифровки");
                    return;
                }

                string decryptedText = "";

                switch (method)
                {
                    case "Шифр Виженера":
                        decryptedText = VigenereProcess(encryptedText, key, false);
                        break;
                    case "Шифр Цезаря":
                        if (int.TryParse(key, out int shift))
                            decryptedText = CaesarProcess(encryptedText, shift, false);
                        else
                            throw new Exception("Для шифра Цезаря ключ должен быть числом");
                        break;
                    default:
                        decryptedText = VigenereProcess(encryptedText, key, false);
                        break;
                }

                DecryptedTextTextBox.Text = decryptedText;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расшифровке: {ex.Message}");
            }
        }

        
        private string VigenereProcess(string text, string key, bool encrypt)
        {
            StringBuilder result = new StringBuilder();
            int keyIndex = 0;

            string cleanKey = CleanText(key);
            if (string.IsNullOrEmpty(cleanKey))
            {
                throw new Exception("Ключ должен содержать русские буквы");
            }

            for (int i = 0; i < text.Length; i++)
            {
                char currentChar = text[i];
                char lowerChar = char.ToLower(currentChar);

                if (RUSSIAN_ALPHABET.Contains(lowerChar.ToString()))
                {
                    int textIndex = RUSSIAN_ALPHABET.IndexOf(lowerChar);
                    int keyCharIndex = RUSSIAN_ALPHABET.IndexOf(cleanKey[keyIndex % cleanKey.Length]);

                    int newIndex;
                    if (encrypt)
                    {
                        newIndex = (textIndex + keyCharIndex) % RUSSIAN_ALPHABET.Length;
                    }
                    else
                    {
                        newIndex = (textIndex - keyCharIndex + RUSSIAN_ALPHABET.Length) % RUSSIAN_ALPHABET.Length;
                    }

                    char newChar = RUSSIAN_ALPHABET[newIndex];

                    if (char.IsUpper(currentChar))
                        result.Append(char.ToUpper(newChar));
                    else
                        result.Append(newChar);

                    keyIndex++;
                }
                else
                {
                    result.Append(currentChar);
                }
            }

            return result.ToString();
        }

       
        private string CaesarProcess(string text, int shift, bool encrypt)
        {
            StringBuilder result = new StringBuilder();

            if (!encrypt)
            {
                shift = -shift;
            }

            foreach (char currentChar in text)
            {
                char lowerChar = char.ToLower(currentChar);

                if (RUSSIAN_ALPHABET.Contains(lowerChar.ToString()))
                {
                    int textIndex = RUSSIAN_ALPHABET.IndexOf(lowerChar);
                    int newIndex = (textIndex + shift + RUSSIAN_ALPHABET.Length) % RUSSIAN_ALPHABET.Length;

                    char newChar = RUSSIAN_ALPHABET[newIndex];

                    if (char.IsUpper(currentChar))
                        result.Append(char.ToUpper(newChar));
                    else
                        result.Append(newChar);
                }
                else
                {
                    result.Append(currentChar);
                }
            }

            return result.ToString();
        }

        private string CleanText(string text)
        {
            StringBuilder clean = new StringBuilder();
            foreach (char c in text.ToLower())
            {
                if (RUSSIAN_ALPHABET.Contains(c.ToString()))
                {
                    clean.Append(c);
                }
            }
            return clean.ToString();
        }

        private void ClearAllButton_Click(object sender, RoutedEventArgs e)
        {
            OriginalTextTextBox.Clear();
            KeyTextBox.Clear();
            EncryptedTextTextBox.Clear();
            EncryptedForDecryptTextBox.Clear();
            DecryptKeyTextBox.Clear();
            DecryptedTextTextBox.Clear();
        }

        private void MethodComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateKeyHint();
        }

        private void DecryptMethodComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDecryptKeyHint();
        }

        private void UpdateKeyHint()
        {
            string method = (MethodComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (method == "Шифр Цезаря")
            {
                KeyHintTextBlock.Text = "Ключ (число, например: 3):";
                KeyTextBox.ToolTip = "Введите число для сдвига (например: 3)";
            }
            else
            {
                KeyHintTextBlock.Text = "Ключ:";
                KeyTextBox.ToolTip = "Введите текстовый ключ";
            }
        }

        private void UpdateDecryptKeyHint()
        {
            string method = (DecryptMethodComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (method == "Шифр Цезаря")
            {
                DecryptKeyHintTextBlock.Text = "Ключ (число, например: 3):";
                DecryptKeyTextBox.ToolTip = "Введите число для сдвига (например: 3)";
            }
            else
            {
                DecryptKeyHintTextBlock.Text = "Ключ:";
                DecryptKeyTextBox.ToolTip = "Введите текстовый ключ";
            }
        }
    }
}