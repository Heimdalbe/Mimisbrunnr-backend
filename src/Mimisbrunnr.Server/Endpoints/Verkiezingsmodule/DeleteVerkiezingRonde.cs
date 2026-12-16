using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class DeleteVerkiezingRonde(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiezingsmoduleResponse.DeleteVerkiezingRonde>>
{
    public override void Configure()
    {
        Delete("/api/verkiezingen/{verkiezingId:int}/rondes/{rondeId:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.DeleteVerkiezingRonde>> ExecuteAsync(CancellationToken ct)
    {
        var verkiezingId = Route<int>("verkiezingId");
        var rondeId = Route<int>("rondeId");
        
        return verkiezingsmoduleService.DeleteVerkiezingRonde(verkiezingId, rondeId, ct);
    }
}