using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
public class Country
{
    public int Id { get; set; }
    public string Name { get; set; }
    public long Population { get; set; }
    public decimal AreaKm2 { get; set; }
    public int CurrencyId { get; set; }
    public string Region { get; set; } 

    
    public virtual Currency Currency { get; set; }
    public virtual ICollection<City> Cities { get; set; } = new List<City>();
}

public class City
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public string Name { get; set; }
    public long Population { get; set; }
    public bool IsCapital { get; set; }

    
    public virtual Country Country { get; set; }
}

public class Currency
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }

    
    public virtual ICollection<Country> Countries { get; set; } = new List<Country>();

}

public class CountriesDbContext : DbContext
{
    public DbSet<Country> Countries { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Currency> Currencies { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Замените на вашу строку подключения
        optionsBuilder.UseSqlServer(@"Server=WIZARD\SQLEXPRESS;Database=Country;Trusted_Connection=true;TrustServerCertificate=true;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Конфигурация связей
        modelBuilder.Entity<Country>()
            .HasOne(c => c.Currency)
            .WithMany(c => c.Countries)
            .HasForeignKey(c => c.CurrencyId);

        modelBuilder.Entity<City>()
            .HasOne(c => c.Country)
            .WithMany(c => c.Cities)
            .HasForeignKey(c => c.CountryId);
    }
}

namespace CountriesApp
{
    public partial class MainWindow : Window
    {
        private CountriesDbContext context = new CountriesDbContext();

        public MainWindow()
        {
            InitializeComponent();
        }

        // ■ 1. Вся информация о странах
        private void ShowAllCountries(object sender, RoutedEventArgs e)
        {
            var countries = context.Countries.ToList();
            ResultsDataGrid.ItemsSource = countries;
            StatusTextBlock.Text = $"Все страны: {countries.Count} записей";
        }

        // ■ 2. Названия стран
        private void ShowCountryNames(object sender, RoutedEventArgs e)
        {
            var countryNames = context.Countries
                .Select(c => new { Название = c.Name })
                .ToList();

            ResultsDataGrid.ItemsSource = countryNames;
            StatusTextBlock.Text = $"Названия стран: {countryNames.Count}";
        }

        // ■ 3. Название столиц
        private void ShowAllCapitals(object sender, RoutedEventArgs e)
        {
            var capitals = context.Cities
                .Where(c => c.IsCapital)
                .Select(c => new { Столица = c.Name })
                .ToList();

            ResultsDataGrid.ItemsSource = capitals;
            StatusTextBlock.Text = $"Столицы: {capitals.Count}";
        }

        // ■ 4. Крупные города конкретной страны
        private void ShowLargeCitiesOfCountry(object sender, RoutedEventArgs e)
        {
            if (CountryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите страну");
                return;
            }

            var selectedCountry = (Country)CountryComboBox.SelectedItem;

            var largeCities = context.Cities
                .Where(c => c.CountryId == selectedCountry.Id && c.Population > 1000000)
                .Select(c => new { Город = c.Name, Население = c.Population })
                .ToList();

            ResultsDataGrid.ItemsSource = largeCities;
            StatusTextBlock.Text = $"Крупные города {selectedCountry.Name}: {largeCities.Count}";
        }

        // ■ 5. Столицы с населением > 5 миллионов
        private void ShowCapitalsOver5M(object sender, RoutedEventArgs e)
        {
            var bigCapitals = context.Cities
                .Where(c => c.IsCapital && c.Population > 5000000)
                .Select(c => new { Столица = c.Name, Население = c.Population })
                .ToList();

            ResultsDataGrid.ItemsSource = bigCapitals;
            StatusTextBlock.Text = $"Столицы >5 млн: {bigCapitals.Count}";
        }

        // ■ 6. Европейские страны
        private void ShowEuropeanCountries(object sender, RoutedEventArgs e)
        {
            var europeanCountries = context.Countries
                .Where(c => c.Region == "Europe")
                .Select(c => new { Страна = c.Name })
                .ToList();

            ResultsDataGrid.ItemsSource = europeanCountries;
            StatusTextBlock.Text = $"Европейские страны: {europeanCountries.Count}";
        }

        // ■ 7. Страны с площадью больше указанной
        private void ShowCountriesByArea(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(AreaTextBox.Text, out decimal minArea))
            {
                MessageBox.Show("Введите число");
                return;
            }

            var largeCountries = context.Countries
                .Where(c => c.AreaKm2 > minArea)
                .Select(c => new { Страна = c.Name, Площадь = c.AreaKm2 })
                .ToList();

            ResultsDataGrid.ItemsSource = largeCountries;
            StatusTextBlock.Text = $"Страны с площадью > {minArea}: {largeCountries.Count}";
        }

        // Загрузка данных при старте
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var countries = context.Countries.ToList();
            CountryComboBox.ItemsSource = countries;
            StatusTextBlock.Text = "Данные загружены";
        }
    }
}