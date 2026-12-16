using Mimisbrunnr.Shared.Common;
using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class GetPubVerkiezingRondes(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<QueryRequest.SkipTake, Result<VerkiezingsmoduleResponse.GetVerkiezingRondes>>
{
    public override void Configure()
    {
        Get("/api/verkiezingen/{id:int}/rondes/pub");
        Roles(AppRoles.Feut, AppRoles.Schacht, AppRoles.Commilitones);
    }

    public override Task<Result<VerkiezingsmoduleResponse.GetVerkiezingRondes>> ExecuteAsync(QueryRequest.SkipTake req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.GetPubVerkiezingRondes(id, ct);
    }
}