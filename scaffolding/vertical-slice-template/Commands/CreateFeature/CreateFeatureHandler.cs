using System.Threading.Tasks;

namespace SyncForge.Features.FeatureName.Commands;

public class CreateFeatureHandler
{
    public Task<int> Handle(CreateFeatureCommand cmd)
    {
        // TODO: implement persistence and return created id
        return Task.FromResult(1);
    }
}
