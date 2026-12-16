using Mimisbrunnr.Shared.Verkiezingsmodule;
using Mimisbrunnr.Shared.Identity;

namespace Mimisbrunnr.Server.Endpoints.Verkiezingsmodule;

public class PostVerkiesbareFunctieKandidaat(IVerkiezingsmoduleService verkiezingsmoduleService) : Endpoint<VerkiezingsmoduleRequest.PostVerkiesbareFunctieKandidaat, Result<VerkiezingsmoduleResponse.PostVerkiesbareFunctieKandidaat>>
{
    public override void Configure()
    {
        Post("/api/verkiezingen/rondes/functies/{id:int}/kandidaten");
        Roles(AppRoles.Kiescomite, AppRoles.Hmdl);
    }

    public override Task<Result<VerkiezingsmoduleResponse.PostVerkiesbareFunctieKandidaat>> ExecuteAsync(VerkiezingsmoduleRequest.PostVerkiesbareFunctieKandidaat req, CancellationToken ct)
    {
        var id = Route<int>("id");
        return verkiezingsmoduleService.PostVerkiesbareFunctieKandidaat(id, req, ct);
    }
}