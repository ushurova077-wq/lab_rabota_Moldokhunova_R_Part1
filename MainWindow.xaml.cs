using System;
using System.Windows;
using System.Windows.Input;

namespace lab_rabota_Moldokhunova_R_
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Подключение обработчика в коде (требование задания)
            BtnAge.Click += BtnAge_Click_Additional;
        }

        // ---- Валидация ----
        private void Number_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
                if (!char.IsDigit(c)) { e.Handled = true; return; }
        }

        private void NoSpace_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space) e.Handled = true;
        }

        // ---- Проверка полей ----
        private bool TryReadProduct(out string name, out decimal price, out int year)
        {
            name = TbName.Text.Trim();
            price = 0;
            year = 0;

            if (string.IsNullOrWhiteSpace(name))
            {
                TbResult.Text = "Ошибка: введите наименование товара.";
                return false;
            }

            if (!decimal.TryParse(TbPrice.Text, out price) || price <= 0)
            {
                TbResult.Text = "Ошибка: цена должна быть положительным числом.";
                return false;
            }

            if (!int.TryParse(TbYear.Text, out year) || year < 1900 || year > DateTime.Now.Year)
            {
                TbResult.Text = $"Ошибка: год должен быть в диапазоне 1900..{DateTime.Now.Year}.";
                return false;
            }

            return true;
        }

        // ---- Метод 1: сколько лет назад выпущен ----
        private void BtnAge_Click(object sender, RoutedEventArgs e)
        {
            if (!TryReadProduct(out string name, out _, out int year)) return;

            int age = DateTime.Now.Year - year;
            TbResult.Text = age == 0
                ? $"Товар «{name}» выпущен в этом году."
                : $"Товар «{name}» выпущен {age} лет назад (год выпуска: {year}).";
        }

        // ---- Метод 2: +20% если есть слово ----
        private void BtnRaise_Click(object sender, RoutedEventArgs e)
        {
            if (!TryReadProduct(out string name, out decimal price, out _)) return;

            string keyword = TbKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                TbResult.Text = "Ошибка: введите слово-триггер (например, TV).";
                return;
            }

            bool contains = name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;

            if (contains)
            {
                decimal newPrice = price * 1.20m;
                TbPrice.Text = newPrice.ToString("0.##");
                TbResult.Text = $"Наименование содержит «{keyword}». Цена увеличена на 20%: {price:0.##} → {newPrice:0.##} руб.";
            }
            else
            {
                TbResult.Text = $"Наименование не содержит «{keyword}». Цена осталась прежней: {price:0.##} руб.";
            }
        }

        // ---- Обработчик, добавленный в коде ----
        private void BtnAge_Click_Additional(object sender, RoutedEventArgs e)
        {
            // Обработчик подключен, можно оставить пустым
        }
    }
}