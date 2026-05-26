using MauiEventos.Models;

namespace MauiEventos.Views;

public partial class DefinicaoEvento : ContentPage
{
    App PropriedadesApp;
    public DefinicaoEvento()
	{
        InitializeComponent();

        PropriedadesApp = (App)Application.Current;

        pck_local.ItemsSource = PropriedadesApp.lista_locais;


        dtInicio.MinimumDate = DateTime.Now;
        dtInicio.MaximumDate = DateTime.Now.AddMonths(2);

        DateTime dataInicio = Convert.ToDateTime(dtInicio.Date);
        dtTermino.MinimumDate = dataInicio.AddDays(1);
        dtTermino.MaximumDate = dataInicio.AddMonths(2);
    }

    private void dtInicio_DateSelected(object sender, DateChangedEventArgs e)
    {
        DatePicker elemento = sender as DatePicker;

        DateTime data_selecionada_checkin = (DateTime)elemento.Date;

        dtTermino.MinimumDate = data_selecionada_checkin.AddDays(1);
        dtTermino.MaximumDate = data_selecionada_checkin.AddMonths(6);
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Evento bcEvento = new Evento()
            {
                NmEvento = nmEvento.Text,
                DtInicio = (DateTime)dtInicio.Date,
                DtTermino = (DateTime)dtTermino.Date,
                LcEvento = (Locais)pck_local.SelectedItem,
                QtdParticipantes = Convert.ToDouble(qtdParticipantes.Text),
                CtParticipante = Convert.ToDouble(ctParticipante.Text),

            };

            await Navigation.PushAsync(new DescricaoEvento()
            {
                BindingContext = bcEvento
            });
        }
        catch (Exception ex) {
            await DisplayAlert("OPS", ex.Message, "OK");
        }
    }
}

