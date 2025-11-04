
using System;
using System.Collections.Generic;
using System.Text;

namespace RateGameGen.ApplicationCore.IRepository.RateDaGame
{
public abstract class GenericUnitOfWorkRepository
{
protected IUsuarioRepository usuariorepository;
protected IListaRepository listarepository;
protected IJuegoRepository juegorepository;
protected IValoracionRepository valoracionrepository;
protected IAdminRepository adminrepository;
protected IPlataformaRepository plataformarepository;
protected IGeneroRepository generorepository;
protected INotificacionRepository notificacionrepository;


public abstract IUsuarioRepository UsuarioRepository {
        get;
}
public abstract IListaRepository ListaRepository {
        get;
}
public abstract IJuegoRepository JuegoRepository {
        get;
}
public abstract IValoracionRepository ValoracionRepository {
        get;
}
public abstract IAdminRepository AdminRepository {
        get;
}
public abstract IPlataformaRepository PlataformaRepository {
        get;
}
public abstract IGeneroRepository GeneroRepository {
        get;
}
public abstract INotificacionRepository NotificacionRepository {
        get;
}
}
}
