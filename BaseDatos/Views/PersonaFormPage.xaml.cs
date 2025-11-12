using BaseDatos.Models;
using BaseDatos.utils;

namespace BaseDatos.Views
{
    public partial class PersonaFormPage : ContentPage
    {
        private readonly PersonaRepo _repo;
        private Persona _persona; // null = crear; con Id = editar

        public PersonaFormPage(PersonaRepo repo, Persona? persona = null)
        {
            InitializeComponent();
            _repo = repo;
            _persona = persona ?? new Persona();
            BindingContext = _persona;

            if (_persona.Id > 0)
            {
                Title = $"Editar (id {_persona.Id})";
                TxtNombre.Text = _persona.Nombre;
            }
            else
            {
                Title = "Nueva persona";
            }
        }

        private async void Guardar_Clicked(object sender, EventArgs e)
        {
            var nombre = TxtNombre.Text?.Trim() ?? "";

            bool ok;
            if (_persona.Id > 0)
            {
                _persona.Nombre = nombre;
                ok = _repo.UpdatePerson(_persona);
            }
            else
            {
                ok = _repo.AddNewPerson(nombre);
            }

            LblMsg.Text = _repo.mensaje;

            if (ok)
            {
                await DisplayAlert("OK", _repo.mensaje, "Cerrar");
                await Navigation.PopAsync(); // volver a la lista y refrescar
            }
            else
            {
                await DisplayAlert("Error", _repo.mensaje, "Cerrar");
            }
        }
    }
}
