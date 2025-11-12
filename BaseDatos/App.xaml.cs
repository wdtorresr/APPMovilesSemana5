namespace BaseDatos
{
    public partial class App : Application
    {
        
        public static utils.PersonaRepo personRepository { get; private set; }
        public App(utils.PersonaRepo repo)
        {
            InitializeComponent();
            personRepository = repo;
            MainPage = new NavigationPage(new Views.PersonasPage(repo));
        }
    }
}
