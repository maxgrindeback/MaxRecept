using Mapster;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using MaxRecept.WebUI.Components.ViewModels;

namespace MaxRecept.WebUI.Mappers;

public class ViewModelMapper
{
    public static void ConfigureMappings()
    {
        //TypeAdapterConfig<AdminUnitViewModel, Unit>
        //    .NewConfig()
        //    .Ignore(dest => dest.Id);

        //TODO ta bort mapper om den inte används
    }
}
