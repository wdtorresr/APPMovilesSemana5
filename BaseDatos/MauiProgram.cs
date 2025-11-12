using BaseDatos.utils;
using Microsoft.Extensions.Logging;

namespace BaseDatos
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            string dbRuta = FileAccessHelper.GetFolderPath("uisrael.db3");
            builder.Services.AddSingleton<PersonaRepo>
                (s => ActivatorUtilities.CreateInstance<PersonaRepo>(s, dbRuta));

            builder.Services.AddTransient<Views.PersonasPage>();
            builder.Services.AddTransient<Views.PersonaFormPage>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
