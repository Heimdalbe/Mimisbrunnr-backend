using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class DeleteVerkiezingVoter(IVerkiezingsmoduleService verkiezingsmoduleService) : EndpointWithoutRequest<Result<VerkiezingsmoduleResponse.DeleteVerkiezingVoter>>
{
    public override void Configure()
    {
        Delete("/api/verkiezingen/{verkiezingId:int}/voters/{voterId:int}");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.DeleteVerkiezingVoter>> ExecuteAsync(CancellationToken ct)
    {
        var verkiezingId = Route<int>("verkiezingId");
        var voterId = Route<int>("voterId");
        
        return verkiezingsmoduleService.DeleteVerkiezingVoter(verkiezingId, voterId, ct);
    }
}