using CoredbInfrastructure.Collections.Tables;
using Microsoft.EntityFrameworkCore;

namespace CoredbInfrastructure.Queries;

public class UserQueryInfrastructure //: IUserCorebankQueryInfrastructure
{
    private readonly EntityFrameworkContext _db;

    public UserQueryInfrastructure(EntityFrameworkContext db)
    {
        _db = db;
    }

    public async Task<int> GetUserIdAsync(string userName)
    {
        return await _db.SiFinUsuarios
            .Where(x=>x.CWinUser == userName && x.LVigente == true)
            .Select(x=>x.IdUsuario)
            .FirstOrDefaultAsync();
    }

    public async Task<List<int>> GetProfilesAsync(int idUser)
    {
        return await _db.SiFinPerfilByUsuarios
            .Join(_db.SiFinUsuarios, pu => pu.IdUsuario, u => u.IdUsuario, (pu, u) => new { pu, u })
            .Where(x => x.u.IdUsuario == idUser && x.pu.Lvigente == true && x.u.LVigente == true)
            .Select(x => x.pu.IdPerfil)
            .ToListAsync();
    }

    public async Task<List<int>> GetAgenciesAsync(int idUser)
    {
        return await _db.SiFinAgenciaByUsuarios
            .Join(_db.SiFinUsuarios, au => au.IdUsuAsig, u => u.IdUsuario, (au, u) => new { au, u })
            .Where(x => x.u.IdUsuario == idUser && x.au.LVigente == true && x.u.LVigente == true)
            .Select(x => x.au.IdAgencia ?? 0)
            .ToListAsync();
    }

    public async Task<List<int>> GetRegionsAsync(int idUser)
    {
        return await _db.SiFinAgenciaByUsuarios
            .Join(_db.SiFinUsuarios, a => a.IdUsuAsig, b => b.IdUsuario, (a, b) => new { a, b })
            .Join(_db.SiFinZonaAgencia, ab => ab.a.IdAgencia, c => c.IdAgencia, (ab, c) => new { ab, c })
            .Where(x => x.ab.b.IdUsuario == idUser && x.ab.a.LVigente == true && x.ab.b.LVigente == true && x.c.LVigente == true)
            .Select(x => x.c.IdZona ?? 0)
            .ToListAsync();
    }
}
