namespace MauiApp6
{
    public partial class MainPage : ContentPage
    {
            double ObliczBMI(double wzrostCM, double wagaKG)
            {
                double wzrostM = wzrostCM / 100.0;
                return wagaKG / (wzrostM * wzrostM);
            }

            string InterpretujBMI(double bmi)
            {
                if (bmi < 18.5) return "Niedowaga";
                else if (bmi < 25) return "Waga prawidlowa";
                else if (bmi < 30) return "Nadwaga";
                else return "Otylosc";
            }
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalculateBMI(object? sender, EventArgs e)
        {
            try
            {
                double wzrost = double.Parse(HeightEntry.Text);
                double waga = double.Parse(WeightEntry.Text);

                double wynikBMI = ObliczBMI(wzrost, waga);
                string interpretacja = InterpretujBMI(wynikBMI);

                ResultLabel.Text = $"BMI: {wynikBMI:F2}\n {interpretacja}";
            }
            catch
            {
                ResultLabel.Text = $"Błąd danych.";
            }
        }
    }
}
