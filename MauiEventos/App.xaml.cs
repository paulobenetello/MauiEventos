using MauiEventos.Models;
using Microsoft.Extensions.DependencyInjection;

namespace MauiEventos
{
    public partial class App : Application
    {
        public List<Locais> lista_locais = new List<Locais>
        {
            new Locais()
            {
                NomeLocal = "Praia de Copacabana",
                PrecoLocal = 800,
            },
            new Locais()
            {
                NomeLocal = "Estadio Pacaembu",
                PrecoLocal = 600,
            },
            new Locais()
            {
                NomeLocal = "Salão de Festa Mansão da Alvorada",
                PrecoLocal = 150,
            },
            new Locais()
            {
                NomeLocal = "Salão Festa Feliz",
                PrecoLocal = 50,
            }
        };

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(
                new NavigationPage(
                new Views.DefinicaoEvento()))
            {
                Width = 400,
                Height = 600
            };
        }
    }
}