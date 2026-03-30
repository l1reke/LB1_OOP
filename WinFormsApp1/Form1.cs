namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Зчитуємо дані з текстових полів
                double x = Convert.ToDouble(textBox1.Text);
                double y = Convert.ToDouble(textBox2.Text);

                // Захист "від дурня": перевірка ділення на нуль, як вимагає методичка 
                if (y == -1 || x == -34)
                {
                    MessageBox.Show("Помилка: знаменник не може дорівнювати нулю!", "Увага");
                    return;
                }

                // Обчислення за формулою Варіанта 4
                double result = ((x + y) / (y + 1)) - ((x * y - 12) / (34 + x));

                // Виведення результату
                label1.Text = "Результат: " + result.ToString("F4");
            }
            catch (FormatException)
            {
                // Якщо користувач ввів літери замість чисел
                MessageBox.Show("Будь ласка, введіть коректні числа (використовуйте кому для дробів).", "Помилка");
                textBox1.Focus();
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != ','))
            {
                e.Handled = true;
            }

            // Забороняємо вводити більше однієї коми
            if ((e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf(',') > -1))
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != ','))
            {
                e.Handled = true;
            }

            // Забороняємо вводити більше однієї коми
            if ((e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf(',') > -1))
            {
                e.Handled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Зчитуємо радіани
                double radians = Convert.ToDouble(textBoxRad.Text);

                // Переводимо в загальну кількість градусів
                double totalDegrees = radians * (180.0 / Math.PI);
                int degrees = (int)totalDegrees;

                // Обчислюємо хвилини
                double fractionalDegree = Math.Abs(totalDegrees - degrees);
                double totalMinutes = fractionalDegree * 60;
                int minutes = (int)totalMinutes;

                // Обчислюємо секунди
                double fractionalMinute = totalMinutes - minutes;
                double seconds = Math.Round(fractionalMinute * 60, 2);

                // Виводимо результат
                labelResult2.Text = $"{radians} рад = {degrees}° {minutes}' {seconds}''";
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректне число.", "Помилка");
                textBoxRad.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Зчитуємо число
                int number = Convert.ToInt32(textBoxTask3.Text);
                int absNumber = Math.Abs(number); // Беремо по модулю на випадок від'ємного

                // Захист "від дурня": перевірка чи число дійсно тризначне
                if (absNumber < 100 || absNumber > 999)
                {
                    MessageBox.Show("Помилка: введіть саме тризначне число (від 100 до 999)!", "Увага");
                    return;
                }

                // Виділяємо окремі цифри
                int a = absNumber / 100;           // Сотні
                int b = (absNumber / 10) % 10;     // Десятки
                int c = absNumber % 10;            // Одиниці

                int sumOfDigits = a + b + c;

                double squareOfNumber = Math.Pow(absNumber, 2);
                double cubeOfSum = Math.Pow(sumOfDigits, 3);

                // Порівнюємо і виводимо true або false
                bool result = (squareOfNumber == cubeOfSum);
                labelResult3.Text = "Результат: " + result.ToString().ToLower();
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть ціле число.", "Помилка");
                textBoxTask3.Focus();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Зчитуємо число
                int number = Convert.ToInt32(textBoxTask3.Text);
                int absNumber = Math.Abs(number); // Беремо по модулю на випадок від'ємного

                // Захист "від дурня": перевірка чи число дійсно тризначне
                if (absNumber < 100 || absNumber > 999)
                {
                    MessageBox.Show("Помилка: введіть саме тризначне число (від 100 до 999)!", "Увага");
                    return;
                }

                // Виділяємо окремі цифри
                int a = absNumber / 100;           // Сотні
                int b = (absNumber / 10) % 10;     // Десятки
                int c = absNumber % 10;            // Одиниці

                int sumOfDigits = a + b + c;

                double squareOfNumber = Math.Pow(absNumber, 2);
                double cubeOfSum = Math.Pow(sumOfDigits, 3);

                // Порівнюємо і виводимо true або false
                bool result = (squareOfNumber == cubeOfSum);
                labelResult3.Text = "Результат: " + result.ToString().ToLower();
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть ціле число.", "Помилка");
                textBoxTask3.Focus();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                // Зчитуємо час кожного плавця
                double time1 = Convert.ToDouble(textBoxTime1.Text);
                double time2 = Convert.ToDouble(textBoxTime2.Text);
                double time3 = Convert.ToDouble(textBoxTime3.Text);

                // Захист "від дурня": час не може бути від'ємним або нульовим
                if (time1 <= 0 || time2 <= 0 || time3 <= 0)
                {
                    MessageBox.Show("Час має бути більшим за нуль!", "Увага");
                    return;
                }

                // Шукаємо мінімальне значення (кращий час)
                double bestTime = Math.Min(time1, Math.Min(time2, time3));

                labelResult4.Text = $"Кращий результат: {bestTime} сек.\nЦе результат переможця запливу!";
            }
            catch (FormatException)
            {
                MessageBox.Show("Введіть коректні числові значення часу.", "Помилка");
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Зчитуємо час кожного плавця
                double time1 = Convert.ToDouble(textBoxTime1.Text);
                double time2 = Convert.ToDouble(textBoxTime2.Text);
                double time3 = Convert.ToDouble(textBoxTime3.Text);

                // Захист "від дурня": час не може бути від'ємним або нульовим
                if (time1 <= 0 || time2 <= 0 || time3 <= 0)
                {
                    MessageBox.Show("Час має бути більшим за нуль!", "Увага");
                    return;
                }

                // Шукаємо мінімальне значення (кращий час)
                double bestTime = Math.Min(time1, Math.Min(time2, time3));

                labelResult4.Text = $"Кращий результат: {bestTime} сек.\nЦе результат переможця запливу!";
            }
            catch (FormatException)
            {
                MessageBox.Show("Введіть коректні числові значення часу.", "Помилка");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                // Зчитуємо число
                int n = Convert.ToInt32(textBoxTask5.Text);

                // Захист: число має бути натуральним (більшим за 0)
                if (n <= 0)
                {
                    MessageBox.Show("Будь ласка, введіть натуральне число (більше за нуль).", "Увага");
                    return;
                }

                // Шукаємо дільники за допомогою циклу
                string divisors = "";
                for (int i = 1; i <= n; i++)
                {
                    if (n % i == 0)
                    {
                        divisors += i + " ";
                    }
                }

                labelResult5.Text = $"Дільники числа {n}:\n{divisors}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Введіть ціле число.", "Помилка");
                textBoxTask5.Focus();
            }
        }

        private void labelResult5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                // Беремо текст і розбиваємо його на масив текстових фрагментів (по пробілах)
                string[] strArray = textBoxTask6.Text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                // Перевірка, чи ввели хоча б два числа
                if (strArray.Length < 2)
                {
                    MessageBox.Show("Введіть хоча б два числа через пробіл.", "Увага");
                    return;
                }

                // Перетворюємо текстовий масив на числовий
                int[] array = new int[strArray.Length];
                for (int i = 0; i < strArray.Length; i++)
                {
                    array[i] = Convert.ToInt32(strArray[i]);
                }

                // Знаходимо мінімум (t) і максимум (M)
                int t = array.Min();
                int M = array.Max();

                // Шукаємо числа, яких немає
                string missingNumbers = "";
                for (int i = t + 1; i < M; i++) // Від t+1 до M-1
                {
                    if (!array.Contains(i))
                    {
                        missingNumbers += i + " ";
                    }
                }

                // Якщо всі числа є
                if (missingNumbers == "")
                {
                    missingNumbers = "таких чисел немає.";
                }

                labelResult6.Text = $"t = {t}, M = {M}\nЧисла з інтервалу ({t}; {M}), яких немає в масиві:\n{missingNumbers}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Масив має містити лише цілі числа, розділені пробілами.", "Помилка");
                textBoxTask6.Focus();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Отримуємо введений текст
            string input = textBoxTask7.Text;
            int count = 0;

            // Перебираємо кожен символ у тексті
            foreach (char c in input)
            {
                if (c == '*' || c == ';' || c == ':')
                {
                    count++;
                }
            }

            labelResult7.Text = $"Кількість знайдених символів (*, ;, :): {count}";
        }
    }
}
