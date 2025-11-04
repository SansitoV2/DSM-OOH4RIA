
using System;
// Definición clase AdminEN
namespace RateGameGen.ApplicationCore.EN.RateDaGame
{
public partial class AdminEN                                                                        : RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN


{
public AdminEN() : base ()
{
}



public AdminEN(int id,
               string nombre, string email, String contrasenya, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN> lista, RateGameGen.ApplicationCore.Enumerated.RateDaGame.RangoEnum valoracion, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN> valoracion_0, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.NotificacionEN> notificacion, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> usuario, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> usuario_0
               )
{
        this.init (Id, nombre, email, contrasenya, lista, valoracion, valoracion_0, notificacion, usuario, usuario_0);
}


public AdminEN(AdminEN admin)
{
        this.init (admin.Id, admin.Nombre, admin.Email, admin.Contrasenya, admin.Lista, admin.Valoracion, admin.Valoracion_0, admin.Notificacion, admin.Usuario, admin.Usuario_0);
}

private void init (int id
                   , string nombre, string email, String contrasenya, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN> lista, RateGameGen.ApplicationCore.Enumerated.RateDaGame.RangoEnum valoracion, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN> valoracion_0, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.NotificacionEN> notificacion, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> usuario, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> usuario_0)
{
        this.Id = id;


        this.Nombre = nombre;

        this.Email = email;

        this.Contrasenya = contrasenya;

        this.Lista = lista;

        this.Valoracion = valoracion;

        this.Valoracion_0 = valoracion_0;

        this.Notificacion = notificacion;

        this.Usuario = usuario;

        this.Usuario_0 = usuario_0;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        AdminEN t = obj as AdminEN;
        if (t == null)
                return false;
        if (Id.Equals (t.Id))
                return true;
        else
                return false;
}

public override int GetHashCode ()
{
        int hash = 13;

        hash += this.Id.GetHashCode ();
        return hash;
}
}
}
