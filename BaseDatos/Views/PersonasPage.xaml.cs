using BaseDatos.Models;
using BaseDatos.utils;

namespace BaseDatos.Views
{
    public partial class PersonasPage : ContentPage
    {
        private readonly PersonaRepo _repo;

        public PersonasPage(PersonaRepo repo)
        {
            InitializeComponent();
            _repo = repo;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            Cargar();
        }

        private void Cargar()
        {
            var data = _repo.GetAllPerson();
            PersonasList.ItemsSource = data;
            LblMsg.Text = _repo.mensaje;
        }

        private async void Agregar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PersonaFormPage(_repo));
        }

        private async void Editar_Clicked(object sender, EventArgs e)
        {
            if ((sender as Button)?.CommandParameter is Persona p)
            {
                await Navigation.PushAsync(new PersonaFormPage(_repo, p));
            }
        }

        private async void Eliminar_Clicked(object sender, EventArgs e)
        {
            if ((sender as Button)?.CommandParameter is Persona p)
            {
                bool confirmar = await DisplayAlert("Confirmar", $"¿Eliminar a \"{p.Nombre}\" (id {p.Id})?", "Sí", "No");
                if (confirmar)
                {
                    if (_repo.DeletePerson(p.Id))
                        await DisplayAlert("OK", _repo.mensaje, "Cerrar");
                    else
                        await DisplayAlert("Error", _repo.mensaje, "Cerrar");

                    Cargar();
                }
            }
        }
    }
}
