using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class PostKandidaatStem(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<VerkiezingsmoduleRequest.PostKandidaatStem, Result<VerkiezingsmoduleResponse.PostKandidaatStem>>
{
    public override void Configure()
    {
        Post("/api/verkiezingen/{verkiezingId:int}/rondes/functies/{functieId:int}/stemmen");
        Roles(AppRoles.Feut, AppRoles.Schacht, AppRoles.Commilitones);
    }

    public override Task<Result<VerkiezingsmoduleResponse.PostKandidaatStem>> ExecuteAsync(VerkiezingsmoduleRequest.PostKandidaatStem req, CancellationToken ct)
    {
        var verkiezingId = Route<int>("verkiezingId");
        var functieId = Route<int>("functieId");
        return verkiezingsmoduleService.PostKandidaatStem(verkiezingId, functieId, req, ct);
    }
}