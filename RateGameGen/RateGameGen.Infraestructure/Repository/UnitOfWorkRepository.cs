

using RateGameGen.ApplicationCore.IRepository.RateDaGame;
using RateGameGen.Infraestructure.Repository.RateDaGame;
using RateGameGen.Infraestructure.CP;
using System;
using System.Collections.Generic;
using System.Text;

namespace RateGameGen.Infraestructure.Repository
{
public class UnitOfWorkRepository : GenericUnitOfWorkRepository
{
SessionCPNHibernate session;


public UnitOfWorkRepository(SessionCPNHibernate session)
{
        this.session = session;
}

public override IUsuarioRepository UsuarioRepository {
        get
        {
                this.usuariorepository = new UsuarioRepository ();
                this.usuariorepository.setSessionCP (session);
                return this.usuariorepository;
        }
}

public override IListaRepository ListaRepository {
        get
        {
                this.listarepository = new ListaRepository ();
                this.listarepository.setSessionCP (session);
                return this.listarepository;
        }
}

public override IJuegoRepository JuegoRepository {
        get
        {
                this.juegorepository = new JuegoRepository ();
                this.juegorepository.setSessionCP (session);
                return this.juegorepository;
        }
}

public override IValoracionRepository ValoracionRepository {
        get
        {
                this.valoracionrepository = new ValoracionRepository ();
                this.valoracionrepository.setSessionCP (session);
                return this.valoracionrepository;
        }
}

public override IAdminRepository AdminRepository {
        get
        {
                this.adminrepository = new AdminRepository ();
                this.adminrepository.setSessionCP (session);
                return this.adminrepository;
        }
}

public override IPlataformaRepository PlataformaRepository {
        get
        {
                this.plataformarepository = new PlataformaRepository ();
                this.plataformarepository.setSessionCP (session);
                return this.plataformarepository;
        }
}

public override IGeneroRepository GeneroRepository {
        get
        {
                this.generorepository = new GeneroRepository ();
                this.generorepository.setSessionCP (session);
                return this.generorepository;
        }
}

public override INotificacionRepository NotificacionRepository {
        get
        {
                this.notificacionrepository = new NotificacionRepository ();
                this.notificacionrepository.setSessionCP (session);
                return this.notificacionrepository;
        }
}
}
}

